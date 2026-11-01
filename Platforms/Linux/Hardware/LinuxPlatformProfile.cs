namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// ACPI <c>platform_profile</c> interface, the firmware-level power mode switch.
///
/// It is the lowest common denominator available on every modern laptop and
/// does not depend on a userspace daemon, so it backs the power mode feature
/// when power-profiles-daemon or tuned are missing or broken.
/// </summary>
public static class LinuxPlatformProfile
{
    public const string ProfilePath = "/sys/firmware/acpi/platform_profile";
    public const string ChoicesPath = "/sys/firmware/acpi/platform_profile_choices";

    public static bool IsAvailable => File.Exists(ProfilePath);

    public static string? ReadActive() => LinuxSysfsControl.ReadTrimmedText(ProfilePath);

    /// <summary>Reads the kernel-advertised profile list (space separated, e.g. <c>low-power balanced performance</c>).</summary>
    public static IReadOnlyList<string> ReadChoices()
    {
        var text = LinuxSysfsControl.ReadTrimmedText(ChoicesPath);
        if (text is null)
            return Array.Empty<string>();

        return text
            .Split([' ', '\t', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public static bool TryWriteProfile(string profile, out string? error) =>
        LinuxSysfsControl.TryWriteValue(ProfilePath, profile, out error);
}
