using System.Globalization;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// Keyboard backlight exposed as a LED class device by the platform driver
/// (<c>/sys/class/leds/platform::kbd_backlight</c> on Lenovo Legion machines).
///
/// Only brightness is modelled: Legion keyboards are single-colour at the LED
/// class level, so there is no RGB surface behind this node.
/// </summary>
public static class LinuxKeyboardBacklight
{
    public const string LedsRoot = "/sys/class/leds";
    public const string NodeNameHint = "kbd_backlight";

    /// <summary>Returns the LED class directory for the keyboard backlight, or <see langword="null"/>.</summary>
    public static string? FindDeviceDirectory()
    {
        try
        {
            if (!Directory.Exists(LedsRoot))
                return null;

            foreach (var directory in Directory.EnumerateDirectories(LedsRoot))
            {
                if (Path.GetFileName(directory).Contains(NodeNameHint, StringComparison.OrdinalIgnoreCase))
                    return directory;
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

    public static int? ReadBrightness() => ReadNode("brightness");

    /// <summary>
    /// Highest brightness the LED exposes. Legion firmware reports 2, which maps
    /// onto the Off/Low/High surface the Windows build offers.
    /// </summary>
    public static int ReadMaxBrightness() => ReadNode("max_brightness") ?? 2;

    public static bool TryWriteBrightness(int brightness, out string? error)
    {
        error = null;
        var directory = FindDeviceDirectory();
        if (directory is null)
        {
            error = $"No keyboard backlight LED was found under {LedsRoot}.";
            return false;
        }

        var max = ReadMaxBrightness();
        var clamped = Math.Clamp(brightness, 0, max);
        return LinuxSysfsControl.TryWriteValue(
            Path.Combine(directory, "brightness"),
            clamped.ToString(CultureInfo.InvariantCulture),
            out error);
    }

    private static int? ReadNode(string name)
    {
        var directory = FindDeviceDirectory();
        return directory is null ? null : LinuxSysfsControl.ReadInt32(Path.Combine(directory, name));
    }
}
