using System.Text.RegularExpressions;

internal sealed record PowerProfileStatus(
    string Source,
    string ActiveProfile,
    PowerProfileOption[] AvailableProfiles,
    bool CanSetProfile,
    string[] Notes)
{
    public static PowerProfileStatus Unknown(string source, params string[] notes) =>
        new(source, string.Empty, [], false, notes);
}

internal sealed record PowerProfileOption(
    string Id,
    string DisplayName,
    bool IsActive);

internal sealed record PowerProfileChangeResult(
    bool Succeeded,
    string ProfileId,
    string Detail);

internal sealed class PowerProfileReader(
    ICommandRunner commandRunner,
    IFileSystem? fileSystem = null)
{
    public PowerProfileStatus Read()
    {
        if (OperatingSystem.IsLinux())
            return new LinuxPowerProfileProvider(commandRunner, fileSystem).Read();

        if (OperatingSystem.IsMacOS())
            return new MacPowerProfileProvider(commandRunner).Read();

        return PowerProfileStatus.Unknown("runtime", "No cross-platform power profile provider is available for this OS.");
    }
}

internal sealed class PowerProfileWriter(
    ICommandResultRunner commandRunner,
    IFileSystem? fileSystem = null)
{
    public PowerProfileChangeResult SetProfile(string requestedProfile)
    {
        if (OperatingSystem.IsLinux())
            return new LinuxPowerProfileProvider(commandRunner, fileSystem).SetProfile(requestedProfile);

        if (OperatingSystem.IsMacOS())
            return new MacPowerProfileProvider(commandRunner).SetProfile(requestedProfile);

        return new PowerProfileChangeResult(false, requestedProfile, "No cross-platform power profile writer is available for this OS.");
    }
}

internal enum LinuxPowerProfileBackend
{
    None,
    PowerProfilesCtl,
    TunedAdm,
    PlatformProfile
}

/// <summary>
/// Linux power profile backend with the same fallback order as the portable
/// Host (<c>LinuxPowerProfileProvider</c> in Platform.Linux): power-profiles-daemon,
/// then tuned, then the ACPI <c>platform_profile</c> sysfs interface. The daemon
/// CLIs are probed before they are trusted because a shipped binary can be
/// broken (for example a distro package without its Python bindings); in that
/// case the CLI degrades to the ACPI node instead of reporting "unknown".
/// </summary>
internal sealed class LinuxPowerProfileProvider(
    ICommandRunner commandRunner,
    IFileSystem? fileSystem = null)
{
    internal const string AcpiProfilePath = "/sys/firmware/acpi/platform_profile";
    internal const string AcpiChoicesPath = "/sys/firmware/acpi/platform_profile_choices";
    internal const string PlatformProfileClassRoot = "/sys/class/platform-profile";

    private static readonly PowerProfileOption[] KnownProfiles =
    [
        new("power-saver", "Power saver", false),
        new("balanced", "Balanced", false),
        new("performance", "Performance", false)
    ];

    private readonly IFileSystem _fileSystem = fileSystem ?? new PhysicalFileSystem();

    public PowerProfileStatus Read()
    {
        var notes = new List<string>();
        var backend = DetectBackend(notes, out var detectedActive);
        switch (backend)
        {
            case LinuxPowerProfileBackend.PowerProfilesCtl:
                return ReadPowerProfilesCtl(detectedActive ?? string.Empty, notes);

            case LinuxPowerProfileBackend.TunedAdm:
                return ReadTunedAdm(detectedActive ?? string.Empty, notes);

            case LinuxPowerProfileBackend.PlatformProfile:
                return ReadPlatformProfile(notes);

            default:
                notes.Add(
                    $"No usable Linux power profile backend was found; neither powerprofilesctl/tuned-adm nor {AcpiProfilePath} reported a profile.");
                return PowerProfileStatus.Unknown("linux-power-profile", notes.ToArray());
        }
    }

    public PowerProfileChangeResult SetProfile(string requestedProfile)
    {
        if (commandRunner is not ICommandResultRunner resultRunner)
            return new PowerProfileChangeResult(false, requestedProfile, "Command runner does not support write result reporting.");

        if (NormalizeKey(requestedProfile).Length == 0)
            return new PowerProfileChangeResult(false, requestedProfile, "A power profile value is required.");

        var notes = new List<string>();
        return DetectBackend(notes, out _) switch
        {
            LinuxPowerProfileBackend.PowerProfilesCtl => SetPowerProfilesCtl(resultRunner, requestedProfile),
            LinuxPowerProfileBackend.TunedAdm => SetTunedAdm(resultRunner, requestedProfile),
            LinuxPowerProfileBackend.PlatformProfile => SetPlatformProfile(resultRunner, requestedProfile),
            _ => new PowerProfileChangeResult(
                false,
                requestedProfile,
                notes.FirstOrDefault() ?? "No usable Linux power profile backend was found.")
        };
    }

    private LinuxPowerProfileBackend DetectBackend(List<string> notes, out string? activeProfile)
    {
        activeProfile = null;

        var powerProfilesCtl = RunCommand("powerprofilesctl", "get");
        if (powerProfilesCtl.Succeeded && !string.IsNullOrWhiteSpace(powerProfilesCtl.StandardOutput))
        {
            activeProfile = powerProfilesCtl.StandardOutput.Trim();
            return LinuxPowerProfileBackend.PowerProfilesCtl;
        }

        if (powerProfilesCtl.ExitCode > 0)
        {
            notes.Add(
                "powerprofilesctl did not return a usable profile (it may be installed without its Python bindings); using the ACPI platform_profile interface instead.");
        }

        var tunedAdm = RunCommand("tuned-adm", "active");
        if (tunedAdm.Succeeded && !string.IsNullOrWhiteSpace(tunedAdm.StandardOutput))
        {
            var tunedActive = ParseTunedActiveProfile(tunedAdm.StandardOutput);
            if (tunedActive.Length > 0)
            {
                activeProfile = tunedActive;
                return LinuxPowerProfileBackend.TunedAdm;
            }
        }

        return FindPlatformProfileTarget() is not null
            ? LinuxPowerProfileBackend.PlatformProfile
            : LinuxPowerProfileBackend.None;
    }

    private PowerProfileStatus ReadPowerProfilesCtl(string activeProfile, List<string> notes)
    {
        var listed = ParsePowerProfilesCtlProfiles(RunCommand("powerprofilesctl", "list").StandardOutput);
        var options = listed.Length == 0
            ? KnownProfiles
                .Select(profile => profile with { IsActive = profile.Id.Equals(activeProfile, StringComparison.OrdinalIgnoreCase) })
                .ToArray()
            : listed
                .Select(id => new PowerProfileOption(
                    id,
                    ToDisplayName(id),
                    id.Equals(activeProfile, StringComparison.OrdinalIgnoreCase)))
                .ToArray();

        return new PowerProfileStatus("linux-powerprofilesctl", activeProfile, options, true, notes.ToArray());
    }

    private PowerProfileStatus ReadTunedAdm(string activeProfile, List<string> notes)
    {
        var listed = ParseTunedProfiles(RunCommand("tuned-adm", "list").StandardOutput);
        var options = listed
            .Select(id => new PowerProfileOption(
                id,
                ToDisplayName(id),
                id.Equals(activeProfile, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        return new PowerProfileStatus("linux-tuned-adm", activeProfile, options, true, notes.ToArray());
    }

    private PowerProfileStatus ReadPlatformProfile(List<string> notes)
    {
        var target = FindPlatformProfileTarget();
        if (target is null)
            return PowerProfileStatus.Unknown("linux-acpi-platform-profile", notes.ToArray());

        var active = ReadPlatformProfileValue(target.ProfilePath);
        var choices = ParseProfileChoices(ReadPlatformProfileValue(target.ChoicesPath));
        var options = choices
            .Select(id => new PowerProfileOption(
                id,
                ToDisplayName(id),
                id.Equals(active, StringComparison.OrdinalIgnoreCase)))
            .ToArray();

        if (!target.CanWrite)
        {
            notes.Add(
                $"{target.ProfilePath} is not writable by the current user; run Scripts/linux/udt-linux-permissions.sh as root (video group) to enable power profile changes.");
        }

        return new PowerProfileStatus("linux-acpi-platform-profile", active, options, target.CanWrite, notes.ToArray());
    }

    private PowerProfileChangeResult SetPowerProfilesCtl(ICommandResultRunner resultRunner, string requestedProfile)
    {
        var profile = MatchProfile(requestedProfile, KnownProfiles.Select(known => known.Id));
        if (string.IsNullOrWhiteSpace(profile))
        {
            return new PowerProfileChangeResult(
                false,
                requestedProfile,
                "Supported Linux power profiles are power-saver, balanced, and performance.");
        }

        var result = resultRunner.RunResult("powerprofilesctl", "set", profile);
        return result.Succeeded
            ? new PowerProfileChangeResult(true, profile, $"powerprofilesctl set {profile} completed.")
            : new PowerProfileChangeResult(false, profile, result.GetSummary());
    }

    private PowerProfileChangeResult SetTunedAdm(ICommandResultRunner resultRunner, string requestedProfile)
    {
        var listed = ParseTunedProfiles(RunCommand("tuned-adm", "list").StandardOutput);
        var profile = listed.Length == 0
            ? NormalizeKey(requestedProfile)
            : MatchProfile(requestedProfile, listed);
        if (string.IsNullOrWhiteSpace(profile))
        {
            return new PowerProfileChangeResult(
                false,
                requestedProfile,
                listed.Length == 0
                    ? "No tuned profile name was reported by tuned-adm list."
                    : $"Supported tuned profiles are {string.Join(", ", listed)}.");
        }

        var result = resultRunner.RunResult("tuned-adm", "profile", profile);
        return result.Succeeded
            ? new PowerProfileChangeResult(true, profile, $"tuned-adm profile {profile} completed.")
            : new PowerProfileChangeResult(false, profile, result.GetSummary());
    }

    private PowerProfileChangeResult SetPlatformProfile(ICommandResultRunner resultRunner, string requestedProfile)
    {
        var target = FindPlatformProfileTarget();
        if (target is null)
            return new PowerProfileChangeResult(false, requestedProfile, $"{AcpiProfilePath} is not available.");

        var choices = ParseProfileChoices(ReadPlatformProfileValue(target.ChoicesPath));
        var profile = choices.Length == 0
            ? MatchProfile(requestedProfile, KnownProfiles.Select(known => known.Id))
            : MatchProfile(requestedProfile, choices);
        if (string.IsNullOrWhiteSpace(profile))
        {
            return new PowerProfileChangeResult(
                false,
                requestedProfile,
                choices.Length == 0
                    ? "Supported Linux power profiles are power-saver, balanced, performance, and custom."
                    : $"Supported ACPI platform profiles on this machine are {string.Join(", ", choices)}.");
        }

        // Refuse to attempt the sysfs write when the desktop user cannot write
        // the node; the write would only fail with EACCES and no actionable hint.
        if (!target.CanWrite)
        {
            return new PowerProfileChangeResult(
                false,
                profile,
                $"{target.ProfilePath} is not writable by the current user. Run Scripts/linux/udt-linux-permissions.sh as root (video group) to enable power profile changes.");
        }

        var result = resultRunner.RunResult("sh", "-c", $"printf %s {Quote(profile)} > {Quote(target.ProfilePath)}");
        if (!result.Succeeded)
            return new PowerProfileChangeResult(false, profile, result.GetSummary());

        // The ACPI firmware may accept the write and still keep the old value;
        // report the read-back instead of a false success.
        var applied = ReadPlatformProfileValue(target.ProfilePath);
        return string.Equals(applied, profile, StringComparison.OrdinalIgnoreCase)
            ? new PowerProfileChangeResult(true, profile, $"ACPI platform_profile set to {profile}.")
            : new PowerProfileChangeResult(
                false,
                profile,
                $"The firmware did not accept the '{profile}' profile (reported '{applied}').");
    }

    private sealed record PlatformProfileTarget(string ProfilePath, string ChoicesPath, bool CanWrite);

    private PlatformProfileTarget? FindPlatformProfileTarget()
    {
        if (!string.IsNullOrWhiteSpace(ReadPlatformProfileValue(AcpiProfilePath)))
            return new PlatformProfileTarget(AcpiProfilePath, AcpiChoicesPath, _fileSystem.IsWritable(AcpiProfilePath));

        foreach (var directory in _fileSystem.EnumerateDirectories(PlatformProfileClassRoot).OrderBy(path => path, StringComparer.Ordinal))
        {
            if (!_fileSystem.GetFileName(directory).StartsWith("platform-profile", StringComparison.OrdinalIgnoreCase))
                continue;

            var profilePath = Combine(directory, "profile");
            if (string.IsNullOrWhiteSpace(ReadPlatformProfileValue(profilePath)))
                continue;

            return new PlatformProfileTarget(profilePath, Combine(directory, "choices"), _fileSystem.IsWritable(profilePath));
        }

        return null;
    }

    private string ReadPlatformProfileValue(string path) => _fileSystem.ReadAllText(path).Trim();

    private CommandResult RunCommand(string fileName, params string[] arguments)
    {
        if (commandRunner is ICommandResultRunner resultRunner)
            return resultRunner.RunResult(fileName, arguments);

        var output = commandRunner.Run(fileName, arguments);
        return string.IsNullOrWhiteSpace(output)
            ? new CommandResult(1, string.Empty, string.Empty)
            : new CommandResult(0, output, string.Empty);
    }

    internal static string[] ParsePowerProfilesCtlProfiles(string output) =>
        Regex.Matches(output, @"^\s*(?:\*\s*)?(?<id>[a-z][a-z0-9-]*):\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
            .Select(match => match.Groups["id"].Value.Trim())
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

    internal static string[] ParseProfileChoices(string value) =>
        value
            .Split([' ', '\t', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

    internal static string ParseTunedActiveProfile(string output)
    {
        foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var colon = line.IndexOf(':');
            if (colon < 0)
                continue;

            if (line[..colon].Trim().Equals("Current active profile", StringComparison.OrdinalIgnoreCase))
                return line[(colon + 1)..].Trim();
        }

        return string.Empty;
    }

    internal static string[] ParseTunedProfiles(string output)
    {
        var profiles = new List<string>();
        foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!line.StartsWith("- ", StringComparison.Ordinal))
                continue;

            var value = line[2..].Trim();
            var descriptionSeparator = value.IndexOf(" - ", StringComparison.Ordinal);
            if (descriptionSeparator > 0)
                value = value[..descriptionSeparator].Trim();
            if (value.Length > 0)
                profiles.Add(value);
        }

        return profiles.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static string? MatchProfile(string requestedProfile, IEnumerable<string> availableProfiles)
    {
        var available = availableProfiles
            .Where(profile => !string.IsNullOrWhiteSpace(profile))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (available.Length == 0)
            return null;

        var normalized = NormalizeKey(requestedProfile);
        if (normalized.Length == 0)
            return null;

        var exact = available.FirstOrDefault(profile =>
            NormalizeKey(profile).Equals(normalized, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact;

        foreach (var alias in ProfileAliases(normalized))
        {
            var match = available.FirstOrDefault(profile =>
                NormalizeKey(profile).Equals(alias, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                return match;
        }

        return null;
    }

    private static string[] ProfileAliases(string normalized) => normalized switch
    {
        "powersaver" or "powersave" or "power-saver" or "quiet" or "battery" or "saver" or "eco" =>
            ["low-power", "power-saver", "powersave"],
        "balanced" or "balance" or "normal" => ["balanced"],
        "performance" or "perf" or "turbo" => ["performance"],
        "lowpower" or "low-power" => ["low-power"],
        "custom" => ["custom"],
        _ => []
    };

    private static string ToDisplayName(string profile) => profile.ToLowerInvariant() switch
    {
        "power-saver" => "Power saver",
        "low-power" => "Low power",
        _ => string.Join(' ', profile.Split(['-', '_'], StringSplitOptions.RemoveEmptyEntries).Select(Capitalize))
    };

    private static string Capitalize(string value) =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : $"{char.ToUpperInvariant(value[0])}{value[1..]}";

    private static string NormalizeKey(string value) =>
        Regex.Replace(value.Trim().ToLowerInvariant(), @"[\s_]+", "-");

    private static string Combine(string directory, string fileName) =>
        $"{directory.TrimEnd('/')}/{fileName}";

    private static string Quote(string value) =>
        "'" + value.Replace("'", "'\\''", StringComparison.Ordinal) + "'";
}

internal sealed class MacPowerProfileProvider(ICommandRunner commandRunner)
{
    public PowerProfileStatus Read()
    {
        var output = commandRunner.Run("pmset", "-g", "custom");
        if (string.IsNullOrWhiteSpace(output))
        {
            return PowerProfileStatus.Unknown(
                "macos-pmset",
                "pmset returned no power profile data.");
        }

        var lowPowerMode = ExtractPmsetInt(output, "lowpowermode");
        var activeProfile = lowPowerMode switch
        {
            1 => "low-power",
            0 => "automatic",
            _ => string.Empty
        };

        return new PowerProfileStatus(
            "macos-pmset",
            activeProfile,
            [
                new("automatic", "Automatic", activeProfile.Equals("automatic", StringComparison.OrdinalIgnoreCase)),
                new("low-power", "Low power", activeProfile.Equals("low-power", StringComparison.OrdinalIgnoreCase))
            ],
            true,
            lowPowerMode is null ? ["pmset lowpowermode was not reported."] : []);
    }

    public PowerProfileChangeResult SetProfile(string requestedProfile)
    {
        if (commandRunner is not ICommandResultRunner resultRunner)
            return new PowerProfileChangeResult(false, requestedProfile, "Command runner does not support write result reporting.");

        var profile = NormalizeProfile(requestedProfile);
        if (string.IsNullOrWhiteSpace(profile))
        {
            return new PowerProfileChangeResult(
                false,
                requestedProfile,
                "Supported macOS power profiles are automatic and low-power.");
        }

        var lowPowerMode = profile.Equals("low-power", StringComparison.OrdinalIgnoreCase) ? "1" : "0";
        var result = resultRunner.RunResult("pmset", "-a", "lowpowermode", lowPowerMode);
        return result.Succeeded
            ? new PowerProfileChangeResult(true, profile, $"pmset lowpowermode {lowPowerMode} completed.")
            : new PowerProfileChangeResult(false, profile, result.GetSummary());
    }

    private static int? ExtractPmsetInt(string text, string key)
    {
        var match = Regex.Match(
            text,
            $@"^\s*{Regex.Escape(key)}\s+(?<value>\d+)\s*$",
            RegexOptions.Multiline | RegexOptions.IgnoreCase);
        return match.Success && int.TryParse(match.Groups["value"].Value, out var value) ? value : null;
    }

    private static string NormalizeProfile(string value)
    {
        var normalized = Regex.Replace(value.Trim().ToLowerInvariant(), @"[\s_]+", "-");
        return normalized switch
        {
            "automatic" or "auto" or "normal" or "balanced" or "balance" => "automatic",
            "low-power" or "lowpower" or "power-saver" or "powersaver" or "quiet" or "battery" => "low-power",
            _ => string.Empty
        };
    }
}
