using System.Globalization;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// Controls published by the out-of-tree <c>legion_laptop</c> module
/// (LenovoLegionLinux). It supersedes <c>ideapad_laptop</c> on Legion machines
/// and adds fan tachometers, fan curves and CPU power limits on top of the
/// conservation-mode / keyboard-backlight switches.
///
/// Only the attributes that overlap the portable feature surface are modelled
/// here; the fan curve and power-limit interfaces are read by their own
/// backends.
/// </summary>
public static class LinuxLegionControl
{
    public const string Root = "/sys/devices/platform/legion";

    public static bool IsLoaded => Directory.Exists(Root);

    public static bool SupportsBatteryConservation => NodeExists("battery_conservation");

    /// <summary>Battery conservation (= charge cap, usually 80 %) is 1 when enabled.</summary>
    public static int? ReadBatteryConservation() => LinuxSysfsControl.ReadInt32(Path.Combine(Root, "battery_conservation"));

    public static bool TryWriteBatteryConservation(bool enabled, out string? error)
    {
        error = null;
        if (!SupportsBatteryConservation)
        {
            error = $"{Root}/battery_conservation is not available.";
            return false;
        }

        return LinuxSysfsControl.TryWriteValue(
            Path.Combine(Root, "battery_conservation"),
            enabled ? "1" : "0",
            out error);
    }

    private static bool NodeExists(string name) => File.Exists(Path.Combine(Root, name));

    /// <summary>Diagnostic helper for the <c>platform_profile</c> values the module registers.</summary>
    public static string? ReadThermalMode() => LinuxSysfsControl.ReadTrimmedText(Path.Combine(Root, "thermalmode"));

    /// <summary>Fan tachometers are exposed through hwmon; true when the module registered its chip.</summary>
    public static bool HasFanTachometers => Directory.Exists(Path.Combine(Root, "hwmon"));

    /// <summary>Formats a fan speed for log output, keeping culture-invariant numbers.</summary>
    public static string FormatFanSpeed(int rpm) => rpm.ToString(CultureInfo.InvariantCulture);
}
