using System.Globalization;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// Controls published by the in-tree <c>ideapad_laptop</c> driver, which binds
/// Lenovo Legion/IdeaPad machines through the VPC2004 ACPI device. Exposes
/// conservation mode (battery charge cap), fan mode, Fn lock, USB charging and
/// camera power without any out-of-tree kernel module.
///
/// The driver's sysfs directory is named after the platform device id
/// (for example <c>VPC2004:00</c>), so it is discovered at runtime rather than
/// hard-coded. Writes require the udev rule installed by the Linux packaging
/// step; without it every write fails with a permission error that is surfaced
/// to the caller.
/// </summary>
public static class LinuxIdeapadControl
{
    public const string DriverRoot = "/sys/bus/platform/drivers/ideapad_acpi";

    private static readonly string[] ControlNodes =
    [
        "conservation_mode",
        "fan_mode",
        "fn_lock",
        "usb_charging",
        "camera_power"
    ];

    /// <summary>Returns the bound VPC2004 sysfs directory, or <see langword="null"/> when the driver is absent.</summary>
    public static string? FindDeviceDirectory()
    {
        try
        {
            if (!Directory.Exists(DriverRoot))
                return null;

            foreach (var directory in Directory.EnumerateDirectories(DriverRoot))
            {
                foreach (var node in ControlNodes)
                {
                    if (File.Exists(Path.Combine(directory, node)))
                        return directory;
                }
            }
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }

        return null;
    }

    public static bool IsAvailable => FindDeviceDirectory() is not null;

    public static bool SupportsConservationMode => NodeExists("conservation_mode");

    public static bool SupportsFanMode => NodeExists("fan_mode");

    public static bool SupportsFnLock => NodeExists("fn_lock");

    public static bool SupportsUsbCharging => NodeExists("usb_charging");

    public static bool SupportsCameraPower => NodeExists("camera_power");

    /// <summary>Conservation mode caps the battery charge (typically 80 %).</summary>
    public static int? ReadConservationMode() => ReadNode("conservation_mode");

    public static bool TryWriteConservationMode(bool enabled, out string? error) =>
        WriteNode("conservation_mode", enabled ? 1 : 0, out error);

    /// <summary>0 = auto/quiet, 1 = performance, 2 = max (machine dependent).</summary>
    public static int? ReadFanMode() => ReadNode("fan_mode");

    public static bool TryWriteFanMode(int mode, out string? error) => WriteNode("fan_mode", mode, out error);

    public static int? ReadFnLock() => ReadNode("fn_lock");

    public static bool TryWriteFnLock(bool on, out string? error) => WriteNode("fn_lock", on ? 1 : 0, out error);

    public static int? ReadUsbCharging() => ReadNode("usb_charging");

    public static bool TryWriteUsbCharging(bool on, out string? error) => WriteNode("usb_charging", on ? 1 : 0, out error);

    public static int? ReadCameraPower() => ReadNode("camera_power");

    public static bool TryWriteCameraPower(bool on, out string? error) => WriteNode("camera_power", on ? 1 : 0, out error);

    private static bool NodeExists(string name)
    {
        var directory = FindDeviceDirectory();
        return directory is not null && File.Exists(Path.Combine(directory, name));
    }

    private static int? ReadNode(string name)
    {
        var directory = FindDeviceDirectory();
        return directory is null ? null : LinuxSysfsControl.ReadInt32(Path.Combine(directory, name));
    }

    private static bool WriteNode(string name, int value, out string? error)
    {
        error = null;
        var directory = FindDeviceDirectory();
        if (directory is null)
        {
            error = $"The ideapad_laptop driver is not bound ({DriverRoot}).";
            return false;
        }

        return LinuxSysfsControl.TryWriteValue(
            Path.Combine(directory, name),
            value.ToString(CultureInfo.InvariantCulture),
            out error);
    }
}
