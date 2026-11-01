using System.Diagnostics;
using UniversalDeviceToolkit.Abstractions.Hardware;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// Linux implementation of <see cref="IPowerProfileProvider"/>.
/// Uses powerprofilesctl (power-profiles-daemon) or tuned-adm when present and
/// actually usable; otherwise falls back to the ACPI platform_profile sysfs
/// interface, which needs no userspace daemon.
/// </summary>
public sealed class LinuxPowerProfileProvider : IPowerProfileProvider
{
    private enum Backend { None, PowerProfilesCtl, TunedAdm, PlatformProfile }

    // Probing shells out, so the result is cached for the process lifetime.
    private static readonly Lazy<Backend> Detected = new(DetectBackendCore, isThreadSafe: true);

    private static Backend DetectBackend() => Detected.Value;

    private static Backend DetectBackendCore()
    {
        // A shipped CLI binary is not proof the daemon works (missing python
        // bindings, stopped service), so probe it once before trusting it.
        if (File.Exists("/usr/bin/powerprofilesctl") &&
            RunCli("/usr/bin/powerprofilesctl", "get") is not null)
        {
            return Backend.PowerProfilesCtl;
        }

        if (File.Exists("/usr/sbin/tuned-adm") &&
            RunCli("/usr/sbin/tuned-adm", "active") is not null)
        {
            return Backend.TunedAdm;
        }

        return LinuxPlatformProfile.IsAvailable ? Backend.PlatformProfile : Backend.None;
    }

    /// <inheritdoc />
    public bool IsAvailable => OperatingSystem.IsLinux() && DetectBackend() != Backend.None;

    /// <inheritdoc />
    public IReadOnlyList<string> GetAvailableProfiles()
    {
        return DetectBackend() switch
        {
            Backend.PowerProfilesCtl => ParseListedProfiles(RunCli("/usr/bin/powerprofilesctl", "list")),
            Backend.TunedAdm => ParseTunedAdmList(),
            Backend.PlatformProfile => LinuxPlatformProfile.ReadChoices(),
            _ => Array.Empty<string>()
        };
    }

    /// <inheritdoc />
    public string? GetActiveProfile()
    {
        return DetectBackend() switch
        {
            Backend.PowerProfilesCtl =>
                RunCli("/usr/bin/powerprofilesctl", "get")?.Trim(),
            Backend.TunedAdm =>
                ParseTunedAdmActive(RunCli("/usr/sbin/tuned-adm", "active")),
            Backend.PlatformProfile => LinuxPlatformProfile.ReadActive(),
            _ => null
        };
    }

    /// <inheritdoc />
    public async Task SetActiveProfileAsync(string profileName)
    {
        switch (DetectBackend())
        {
            case Backend.PowerProfilesCtl:
                await RunCliAsync("/usr/bin/powerprofilesctl", "set", profileName).ConfigureAwait(false);
                break;
            case Backend.TunedAdm:
                await RunCliAsync("/usr/sbin/tuned-adm", "profile", profileName).ConfigureAwait(false);
                break;
            case Backend.PlatformProfile:
                if (!LinuxPlatformProfile.TryWriteProfile(profileName, out var error))
                {
                    throw new InvalidOperationException(
                        error ?? $"Failed to write the '{profileName}' ACPI platform profile.");
                }

                break;
            default:
                throw new NotSupportedException("No supported power profile backend is available.");
        }
    }

    /// <summary>
    /// Parses <c>powerprofilesctl list</c> output. Driver rows such as
    /// <c>CpuDriver: amd_pstate</c> are not profiles.
    /// </summary>
    public static IReadOnlyList<string> ParseListedProfiles(string? output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return Array.Empty<string>();

        var profiles = new List<string>();
        foreach (var line in output.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.Length == 0 || !trimmed.EndsWith(':'))
                continue;
            if (trimmed.Contains(' ', StringComparison.Ordinal) && !trimmed.StartsWith('*'))
                continue;

            var cleaned = trimmed.TrimStart('*').Trim().TrimEnd(':').Trim();
            if (string.IsNullOrWhiteSpace(cleaned) || cleaned.Contains(' ', StringComparison.Ordinal))
                continue;
            profiles.Add(cleaned);
        }

        return profiles.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static IReadOnlyList<string> ParseTunedAdmList()
    {
        var output = RunCli("/usr/sbin/tuned-adm", "list");
        if (output is null) return Array.Empty<string>();

        var profiles = new List<string>();
        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (line.StartsWith("Available profiles:", StringComparison.OrdinalIgnoreCase))
                continue;
            if (line.StartsWith("- ", StringComparison.Ordinal))
                profiles.Add(line[2..].Trim());
        }

        return profiles;
    }

    private static string? ParseTunedAdmActive(string? output)
    {
        if (output is null) return null;
        foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (line.StartsWith("Current active profile:", StringComparison.OrdinalIgnoreCase))
            {
                var colon = line.IndexOf(':');
                return colon >= 0 ? line[(colon + 1)..].Trim() : null;
            }
        }
        return null;
    }

    private static string? RunCli(string executable, params string[] args)
    {
        try
        {
            var psi = new ProcessStartInfo(executable)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            foreach (var arg in args)
                psi.ArgumentList.Add(arg);

            using var process = Process.Start(psi);
            if (process is null)
                return null;

            var output = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit(5000);
            return string.IsNullOrWhiteSpace(output) ? null : output;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or IOException or InvalidOperationException)
        {
            // A missing/broken helper CLI is expected; callers fall back to the
            // next backend instead of surfacing a probe failure to the UI.
            return null;
        }
    }

    private static async Task RunCliAsync(string executable, params string[] args)
    {
        var psi = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        foreach (var arg in args)
            psi.ArgumentList.Add(arg);

        using var process = Process.Start(psi);
        if (process is not null)
            await process.WaitForExitAsync().ConfigureAwait(false);
    }
}
