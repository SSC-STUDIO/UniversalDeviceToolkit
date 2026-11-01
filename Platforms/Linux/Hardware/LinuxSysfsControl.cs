using System.Globalization;

namespace UniversalDeviceToolkit.Platform.Linux.Hardware;

/// <summary>
/// Small sysfs reader/writer shared by the Linux control backends.
///
/// Reads tolerate a missing node (returns <see langword="null"/>) so capability
/// probes stay cheap on machines without the driver. Writes report the failing
/// path and message instead of throwing, because a read-only attribute is the
/// normal state until udev grants the desktop user access.
/// </summary>
public static class LinuxSysfsControl
{
    /// <summary>Reads a trimmed single-value node, or <see langword="null"/> when absent/unreadable.</summary>
    public static string? ReadTrimmedText(string path)
    {
        try
        {
            if (!File.Exists(path))
                return null;

            var text = File.ReadAllText(path).Trim();
            return text.Length == 0 ? null : text;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Reads an integer sysfs node, or <see langword="null"/> when absent or malformed.</summary>
    public static int? ReadInt32(string path)
    {
        var text = ReadTrimmedText(path);
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    /// <summary>Writes a single value to a sysfs node.</summary>
    public static bool TryWriteValue(string path, string value, out string? error)
    {
        error = null;
        try
        {
            File.WriteAllText(path, value);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            error = $"{path}: {ex.Message}";
            return false;
        }
    }
}
