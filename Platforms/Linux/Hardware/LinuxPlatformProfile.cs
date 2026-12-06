using UniversalDeviceToolkit.Platform.Linux.IO;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// ACPI power-mode switch ("platform profile"), the firmware-level power mode
/// that backs the power mode feature when no userspace power daemon is usable.
///
/// Two sysfs interfaces can expose the same firmware state: the legacy
/// <c>/sys/firmware/acpi/platform_profile</c> attributes and, on newer kernels,
/// a <c>platform-profile</c> class device
/// (<c>/sys/class/platform-profile/platform-profile-N</c>). Reads prefer the
/// legacy node and fall back to the class device; writes try every available
/// node so machines that only publish one of them still work. Both nodes are
/// root-owned by default, so <c>Scripts/linux/udt-linux-permissions.sh</c>
/// grants the video group write access to them.
/// </summary>
public static class LinuxPlatformProfile
{
    public const string ProfilePath = "/sys/firmware/acpi/platform_profile";
    public const string ChoicesPath = "/sys/firmware/acpi/platform_profile_choices";
    public const string ClassRoot = "/sys/class/platform-profile";

    private const string ProfileFileName = "profile";
    private const string ChoicesFileName = "choices";
    private const string InterfaceNameFileName = "name";
    private const string ClassDeviceNamePrefix = "platform-profile";

    /// <summary>True when either the legacy ACPI node or a platform-profile class device exists.</summary>
    public static bool IsAvailable => IsAvailableOn(PhysicalLinuxFileSystem.Instance);

    public static bool IsAvailableOn(ILinuxFileSystem fileSystem) =>
        fileSystem.FileExists(ProfilePath) || FindClassDeviceDirectory(fileSystem) is not null;

    /// <summary>Reads the active profile, preferring the legacy ACPI node.</summary>
    public static string? ReadActive() => ReadActive(PhysicalLinuxFileSystem.Instance);

    public static string? ReadActive(ILinuxFileSystem fileSystem) =>
        ReadTrimmed(fileSystem, ProfilePath) ?? ReadClassValue(fileSystem, ProfileFileName);

    /// <summary>Reads the kernel-advertised profile list (space separated, e.g. <c>low-power balanced performance</c>).</summary>
    public static IReadOnlyList<string> ReadChoices() => ReadChoices(PhysicalLinuxFileSystem.Instance);

    public static IReadOnlyList<string> ReadChoices(ILinuxFileSystem fileSystem)
    {
        var text = ReadTrimmed(fileSystem, ChoicesPath) ?? ReadClassValue(fileSystem, ChoicesFileName);
        if (text is null)
            return Array.Empty<string>();

        return text
            .Split([' ', '\t', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>Name the kernel reports for the class device (for example <c>lenovo-legion</c>), when present.</summary>
    public static string? ReadInterfaceName() => ReadInterfaceName(PhysicalLinuxFileSystem.Instance);

    public static string? ReadInterfaceName(ILinuxFileSystem fileSystem) =>
        ReadClassValue(fileSystem, InterfaceNameFileName);

    /// <summary>
    /// Returns the <c>platform-profile</c> class device directory that publishes
    /// a <c>profile</c> attribute, or <see langword="null"/> when the newer
    /// kernel interface is absent.
    /// </summary>
    public static string? FindClassDeviceDirectory(ILinuxFileSystem fileSystem)
    {
        foreach (var directory in fileSystem.EnumerateDirectories(ClassRoot))
        {
            var name = Path.GetFileName(directory.TrimEnd('/'));
            if (name is null || !name.StartsWith(ClassDeviceNamePrefix, StringComparison.OrdinalIgnoreCase))
                continue;

            if (fileSystem.FileExists(Combine(directory, ProfileFileName)))
                return directory.TrimEnd('/');
        }

        return null;
    }

    /// <summary>
    /// Writes the requested profile to the ACPI interface. The legacy node is
    /// tried first because it is the node the permission helper and the Host
    /// have historically targeted; the class device is the fallback for newer
    /// kernels that stop publishing the legacy attributes.
    /// </summary>
    public static bool TryWriteProfile(string profile, out string? error)
    {
        error = null;
        var value = profile?.Trim() ?? string.Empty;
        if (value.Length == 0)
        {
            error = "A platform profile value is required.";
            return false;
        }

        var candidates = new List<string>();
        if (File.Exists(ProfilePath))
            candidates.Add(ProfilePath);

        var classDirectory = FindClassDeviceDirectory(PhysicalLinuxFileSystem.Instance);
        if (classDirectory is not null)
        {
            var classPath = Combine(classDirectory, ProfileFileName);
            if (File.Exists(classPath))
                candidates.Add(classPath);
        }

        if (candidates.Count == 0)
        {
            error = $"Neither {ProfilePath} nor {ClassRoot} exposes a platform_profile attribute.";
            return false;
        }

        var failures = new List<string>();
        foreach (var path in candidates)
        {
            if (LinuxSysfsControl.TryWriteValue(path, value, out var writeError))
                return true;

            failures.Add(writeError ?? path);
        }

        error = string.Join("; ", failures);
        return false;
    }

    private static string? ReadClassValue(ILinuxFileSystem fileSystem, string fileName)
    {
        var directory = FindClassDeviceDirectory(fileSystem);
        return directory is null ? null : ReadTrimmed(fileSystem, Combine(directory, fileName));
    }

    private static string? ReadTrimmed(ILinuxFileSystem fileSystem, string path)
    {
        var text = fileSystem.ReadText(path)?.Trim();
        return string.IsNullOrEmpty(text) ? null : text;
    }

    private static string Combine(string directory, string fileName) =>
        $"{directory.TrimEnd('/')}/{fileName}";
}
