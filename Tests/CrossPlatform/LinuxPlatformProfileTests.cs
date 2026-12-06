using UniversalDeviceToolkit.Platform.Linux.Hardware;
using UniversalDeviceToolkit.Platform.Linux.IO;
using Xunit;

namespace UniversalDeviceToolkit.CrossPlatform.Tests;

/// <summary>
/// The ACPI power-mode switch is exposed as the legacy
/// /sys/firmware/acpi/platform_profile node and, on newer kernels, as a
/// platform-profile class device. Reads prefer the legacy node and fall back to
/// the class device.
/// </summary>
public sealed class LinuxPlatformProfileTests
{
    private const string LegacyProfile = "/sys/firmware/acpi/platform_profile";
    private const string LegacyChoices = "/sys/firmware/acpi/platform_profile_choices";
    private const string ClassProfile = "/sys/class/platform-profile/platform-profile-0/profile";
    private const string ClassChoices = "/sys/class/platform-profile/platform-profile-0/choices";
    private const string ClassName = "/sys/class/platform-profile/platform-profile-0/name";

    [Fact]
    public void ReadActive_ShouldPreferTheLegacyAcpiNodeWhenBothExist()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>
        {
            [LegacyProfile] = "balanced\n",
            [ClassProfile] = "performance\n"
        });

        Assert.True(LinuxPlatformProfile.IsAvailableOn(fileSystem));
        Assert.Equal("balanced", LinuxPlatformProfile.ReadActive(fileSystem));
    }

    [Fact]
    public void ReadActive_ShouldFallBackToThePlatformProfileClassDevice()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>
        {
            [ClassProfile] = "performance\n",
            [ClassName] = "lenovo-legion\n"
        });

        Assert.True(LinuxPlatformProfile.IsAvailableOn(fileSystem));
        Assert.Equal("performance", LinuxPlatformProfile.ReadActive(fileSystem));
        Assert.Equal("lenovo-legion", LinuxPlatformProfile.ReadInterfaceName(fileSystem));
    }

    [Fact]
    public void ReadChoices_ShouldFallBackToThePlatformProfileClassDevice()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>
        {
            [ClassProfile] = "performance\n",
            [ClassChoices] = "low-power balanced performance custom\n"
        });

        var choices = LinuxPlatformProfile.ReadChoices(fileSystem);

        Assert.Equal(["low-power", "balanced", "performance", "custom"], choices);
    }

    [Fact]
    public void ReadChoices_ShouldPreferLegacyChoicesAndDeduplicate()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>
        {
            [LegacyProfile] = "balanced\n",
            [LegacyChoices] = "low-power balanced performance balanced\n",
            [ClassChoices] = "ignored choices\n"
        });

        Assert.Equal(["low-power", "balanced", "performance"], LinuxPlatformProfile.ReadChoices(fileSystem));
    }

    [Fact]
    public void IsAvailable_ShouldBeFalseWithoutEitherInterface()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>());

        Assert.False(LinuxPlatformProfile.IsAvailableOn(fileSystem));
        Assert.Null(LinuxPlatformProfile.ReadActive(fileSystem));
        Assert.Empty(LinuxPlatformProfile.ReadChoices(fileSystem));
        Assert.Null(LinuxPlatformProfile.FindClassDeviceDirectory(fileSystem));
        Assert.Null(LinuxPlatformProfile.ReadInterfaceName(fileSystem));
    }

    [Fact]
    public void FindClassDeviceDirectory_ShouldIgnoreEntriesWithoutProfileAttribute()
    {
        var fileSystem = new MemoryLinuxFileSystem(new Dictionary<string, string>
        {
            ["/sys/class/platform-profile/platform-profile-9/uevent"] = string.Empty
        });

        Assert.Null(LinuxPlatformProfile.FindClassDeviceDirectory(fileSystem));
        Assert.False(LinuxPlatformProfile.IsAvailableOn(fileSystem));
    }
}
