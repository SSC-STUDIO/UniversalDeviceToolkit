using FluentAssertions;
using Xunit;

namespace UniversalDeviceToolkit.CrossPlatform.Tests;

public sealed class PowerProfileProviderTests
{
    [Fact]
    public void LinuxProvider_Read_ShouldUsePowerprofilesctlWhenProbeSucceeds()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = Success("balanced\n"),
            ["powerprofilesctl list"] = Success("""
              power-saver:
                Driver:     placeholder

            * balanced:
                Driver:     placeholder

              performance:
                Driver:     placeholder
                Degraded:   no
            """)
        });

        var status = new LinuxPowerProfileProvider(runner, new FakeFileSystem()).Read();

        status.Source.Should().Be("linux-powerprofilesctl");
        status.ActiveProfile.Should().Be("balanced");
        status.CanSetProfile.Should().BeTrue();
        status.AvailableProfiles.Should().BeEquivalentTo(
        [
            new PowerProfileOption("power-saver", "Power saver", false),
            new PowerProfileOption("balanced", "Balanced", true),
            new PowerProfileOption("performance", "Performance", false)
        ]);
        status.Notes.Should().BeEmpty();
    }

    [Fact]
    public void LinuxProvider_Read_ShouldFallBackToAcpiWhenPowerprofilesctlIsBroken()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'")
        });
        var fileSystem = new FakeFileSystem(AcpiFiles(), writable: []);

        var status = new LinuxPowerProfileProvider(runner, fileSystem).Read();

        status.Source.Should().Be("linux-acpi-platform-profile");
        status.ActiveProfile.Should().Be("performance");
        status.CanSetProfile.Should().BeFalse();
        status.AvailableProfiles.Should().BeEquivalentTo(
        [
            new PowerProfileOption("low-power", "Low power", false),
            new PowerProfileOption("balanced", "Balanced", false),
            new PowerProfileOption("performance", "Performance", true),
            new PowerProfileOption("custom", "Custom", false)
        ]);
        status.Notes.Should().Contain(note => note.Contains("powerprofilesctl", StringComparison.OrdinalIgnoreCase));
        status.Notes.Should().Contain(note => note.Contains("not writable", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LinuxProvider_Read_ShouldReportAcpiProfileAsSettableWhenNodeIsWritable()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'")
        });
        var fileSystem = new FakeFileSystem(
            AcpiFiles(),
            writable: ["/sys/firmware/acpi/platform_profile"]);

        var status = new LinuxPowerProfileProvider(runner, fileSystem).Read();

        status.Source.Should().Be("linux-acpi-platform-profile");
        status.ActiveProfile.Should().Be("performance");
        status.CanSetProfile.Should().BeTrue();
        status.Notes.Should().NotContain(note => note.Contains("not writable", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void LinuxProvider_Read_ShouldUsePlatformProfileClassDeviceWhenLegacyNodeIsMissing()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'")
        });
        var fileSystem = new FakeFileSystem(new Dictionary<string, string>
        {
            ["/sys/class/platform-profile/platform-profile-0/profile"] = "balanced\n",
            ["/sys/class/platform-profile/platform-profile-0/choices"] = "low-power balanced performance\n",
            ["/sys/class/platform-profile/platform-profile-0/name"] = "lenovo-legion\n"
        });

        var status = new LinuxPowerProfileProvider(runner, fileSystem).Read();

        status.Source.Should().Be("linux-acpi-platform-profile");
        status.ActiveProfile.Should().Be("balanced");
        status.AvailableProfiles.Select(option => option.Id)
            .Should().Equal("low-power", "balanced", "performance");
    }

    [Fact]
    public void LinuxProvider_Read_ShouldReportUnknownWhenNoBackendIsUsable()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>());

        var status = new LinuxPowerProfileProvider(runner, new FakeFileSystem()).Read();

        status.ActiveProfile.Should().BeEmpty();
        status.CanSetProfile.Should().BeFalse();
        status.AvailableProfiles.Should().BeEmpty();
        status.Notes.Should().NotBeEmpty();
    }

    [Fact]
    public void LinuxProvider_SetProfile_ShouldNormalizeAndRunPowerprofilesctl()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = Success("balanced\n"),
            ["powerprofilesctl set power-saver"] = Success("")
        });

        var result = new LinuxPowerProfileProvider(runner, new FakeFileSystem()).SetProfile("quiet");

        result.Succeeded.Should().BeTrue();
        result.ProfileId.Should().Be("power-saver");
        runner.Commands.Should().Contain("powerprofilesctl set power-saver");
    }

    [Fact]
    public void LinuxProvider_SetProfile_WhenProfileIsUnknown_ShouldFailBeforeRunningSet()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = Success("balanced\n")
        });

        var result = new LinuxPowerProfileProvider(runner, new FakeFileSystem()).SetProfile("warp");

        result.Succeeded.Should().BeFalse();
        result.Detail.Should().Contain("power-saver");
        runner.Commands.Should().NotContain(command => command.Contains(" set ", StringComparison.Ordinal));
    }

    [Fact]
    public void LinuxProvider_SetProfile_WithAcpiBackend_ShouldWriteTheWritableSysfsNode()
    {
        var fileSystem = new FakeFileSystem(
            AcpiFiles(),
            writable: ["/sys/firmware/acpi/platform_profile"]);
        var writeCommand = "sh -c printf %s 'performance' > '/sys/firmware/acpi/platform_profile'";
        var runner = new FakeCommandRunner(
            new Dictionary<string, CommandResult>
            {
                ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'"),
                [writeCommand] = Success("")
            },
            onCommand: command =>
            {
                if (command.Equals(writeCommand, StringComparison.Ordinal))
                    fileSystem.Set("/sys/firmware/acpi/platform_profile", "performance\n");
            });

        var result = new LinuxPowerProfileProvider(runner, fileSystem).SetProfile("performance");

        result.Succeeded.Should().BeTrue();
        result.ProfileId.Should().Be("performance");
        fileSystem.ReadAllText("/sys/firmware/acpi/platform_profile").Trim().Should().Be("performance");
        runner.Commands.Should().Contain(writeCommand);
    }

    [Fact]
    public void LinuxProvider_SetProfile_WithAcpiBackend_ShouldMapPowerSaverToLowPower()
    {
        var fileSystem = new FakeFileSystem(
            AcpiFiles(),
            writable: ["/sys/firmware/acpi/platform_profile"]);
        var writeCommand = "sh -c printf %s 'low-power' > '/sys/firmware/acpi/platform_profile'";
        var runner = new FakeCommandRunner(
            new Dictionary<string, CommandResult>
            {
                ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'"),
                [writeCommand] = Success("")
            },
            onCommand: command =>
            {
                if (command.Equals(writeCommand, StringComparison.Ordinal))
                    fileSystem.Set("/sys/firmware/acpi/platform_profile", "low-power\n");
            });

        var result = new LinuxPowerProfileProvider(runner, fileSystem).SetProfile("power-saver");

        result.Succeeded.Should().BeTrue();
        result.ProfileId.Should().Be("low-power");
        runner.Commands.Should().Contain(writeCommand);
    }

    [Fact]
    public void LinuxProvider_SetProfile_WithAcpiBackend_ShouldRefuseToWriteReadOnlyNode()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = new(1, "", "ModuleNotFoundError: No module named 'gi'")
        });
        var fileSystem = new FakeFileSystem(AcpiFiles(), writable: []);

        var result = new LinuxPowerProfileProvider(runner, fileSystem).SetProfile("performance");

        result.Succeeded.Should().BeFalse();
        result.Detail.Should().Contain("not writable");
        runner.Commands.Should().NotContain(command => command.StartsWith("sh ", StringComparison.Ordinal));
    }

    [Fact]
    public void LinuxProvider_SetProfile_WhenCommandFails_ShouldSurfaceCommandSummary()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["powerprofilesctl get"] = Success("balanced\n"),
            ["powerprofilesctl set performance"] = new(1, "", "performance profile unavailable")
        });

        var result = new LinuxPowerProfileProvider(runner, new FakeFileSystem()).SetProfile("performance");

        result.Succeeded.Should().BeFalse();
        result.Detail.Should().Contain("performance profile unavailable");
    }

    [Fact]
    public void ParsePowerProfilesCtlProfiles_ShouldIgnoreDriverRows()
    {
        var profiles = LinuxPowerProfileProvider.ParsePowerProfilesCtlProfiles("""
              power-saver:
                Driver:     amd_pstate

            * balanced:
                Driver:     amd_pstate
                CpuDriver:  amd_pstate

              performance:
                Driver:     amd_pstate
                Degraded:   no
            """);

        profiles.Should().Equal("power-saver", "balanced", "performance");
    }

    [Fact]
    public void ParseTunedProfiles_ShouldStripDescriptions()
    {
        var profiles = LinuxPowerProfileProvider.ParseTunedProfiles("""
        Available profiles:
        - balanced                    - Generic balanced profile
        - powersave
        Current active profile: balanced
        """);

        profiles.Should().Equal("balanced", "powersave");
        LinuxPowerProfileProvider.ParseTunedActiveProfile("Current active profile: balanced\n")
            .Should().Be("balanced");
    }

    [Fact]
    public void MacProvider_ShouldReadLowPowerMode()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["pmset -g custom"] = Success("""
            Battery Power:
             lowpowermode         1
             displaysleep         2
            AC Power:
             lowpowermode         1
             displaysleep         10
            """)
        });

        var status = new MacPowerProfileProvider(runner).Read();

        status.Source.Should().Be("macos-pmset");
        status.ActiveProfile.Should().Be("low-power");
        status.CanSetProfile.Should().BeTrue();
        status.AvailableProfiles.Should().BeEquivalentTo(
        [
            new PowerProfileOption("automatic", "Automatic", false),
            new PowerProfileOption("low-power", "Low power", true)
        ]);
        status.Notes.Should().BeEmpty();
    }

    [Fact]
    public void MacProvider_SetProfile_ShouldRunPmset()
    {
        var runner = new FakeCommandRunner(new Dictionary<string, CommandResult>
        {
            ["pmset -a lowpowermode 0"] = Success("")
        });

        var result = new MacPowerProfileProvider(runner).SetProfile("balanced");

        result.Succeeded.Should().BeTrue();
        result.ProfileId.Should().Be("automatic");
        runner.Commands.Should().ContainSingle().Which.Should().Be("pmset -a lowpowermode 0");
    }

    private static IReadOnlyDictionary<string, string> AcpiFiles() => new Dictionary<string, string>
    {
        ["/sys/firmware/acpi/platform_profile"] = "performance\n",
        ["/sys/firmware/acpi/platform_profile_choices"] = "low-power balanced performance custom\n"
    };

    private static CommandResult Success(string output) => new(0, output, "");

    private sealed class FakeFileSystem(
        IReadOnlyDictionary<string, string>? files = null,
        IReadOnlyCollection<string>? writable = null) : IFileSystem
    {
        private readonly Dictionary<string, string> _files =
            files is null ? new(StringComparer.Ordinal) : new(files, StringComparer.Ordinal);

        public void Set(string path, string contents) => _files[path] = contents;

        public string ReadAllText(string path) => _files.TryGetValue(path, out var value) ? value : string.Empty;

        public IEnumerable<string> EnumerateDirectories(string path)
        {
            var prefix = path.TrimEnd('/') + "/";
            return _files.Keys
                .Where(file => file.StartsWith(prefix, StringComparison.Ordinal))
                .Select(file =>
                {
                    var relativePath = file[prefix.Length..];
                    var separator = relativePath.IndexOf('/');
                    return separator < 0 ? string.Empty : prefix + relativePath[..separator];
                })
                .Where(directory => directory.Length > 0)
                .Distinct(StringComparer.Ordinal);
        }

        public IEnumerable<string> EnumerateFiles(string path, string searchPattern) => [];

        public bool DirectoryExists(string path) =>
            _files.Keys.Any(file => file.StartsWith(path.TrimEnd('/') + "/", StringComparison.Ordinal));

        public string GetFileName(string path) => path.TrimEnd('/').Split('/').Last();

        public bool IsWritable(string path) => writable is not null && writable.Contains(path);
    }

    private sealed class FakeCommandRunner(
        IReadOnlyDictionary<string, CommandResult> results,
        Action<string>? onCommand = null) : ICommandResultRunner
    {
        public List<string> Commands { get; } = [];

        public string Run(string fileName, params string[] arguments)
        {
            var result = RunResult(fileName, arguments);
            return result.Succeeded ? result.StandardOutput : string.Empty;
        }

        public CommandResult RunResult(string fileName, params string[] arguments)
        {
            var key = string.Join(' ', new[] { fileName }.Concat(arguments));
            Commands.Add(key);
            onCommand?.Invoke(key);
            return results.TryGetValue(key, out var result) ? result : new CommandResult(1, "", "not found");
        }
    }
}
