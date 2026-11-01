using UniversalDeviceToolkit.Abstractions.Platform;

namespace UniversalDeviceToolkit.Platform.Linux;

/// <summary>
/// Linux implementation of <see cref="IPlatformServices"/>.
/// Detects feature availability by probing well-known sysfs / procfs paths and CLI tools.
/// </summary>
public sealed class LinuxPlatformServices : IPlatformServices
{
    private readonly IPlatformProbe _probe;

    public LinuxPlatformServices(IPlatformProbe? probe = null)
    {
        _probe = probe ?? new PhysicalPlatformProbe();
    }

    /// <inheritdoc />
    public string PlatformName => "linux";

    /// <inheritdoc />
    public bool SupportsGpuManagement =>
        _probe.FileExists("/usr/bin/nvidia-smi") ||
        _probe.FileExists("/usr/bin/rocm-smi") ||
        HasDrmGpu();

    /// <inheritdoc />
    /// <remarks>
    /// hwmon attributes live directly inside each <c>hwmonN</c> device
    /// directory, so a single level is enough. A recursive walk is wrong here:
    /// every <c>/sys/class/hwmon/hwmonN</c> entry is a symlink into
    /// <c>/sys/devices</c>, and following it re-enters the same device tree
    /// forever (observed as a 100&#160;% CPU spin on Legion machines once the
    /// legion_laptop module added its hwmon device).
    /// </remarks>
    public bool SupportsFanControl =>
        _probe.DirectoryExists("/sys/class/hwmon") &&
        _probe.EnumerateDirectories("/sys/class/hwmon")
            .Any(directory => _probe.EnumerateFiles(directory, "pwm*").Count > 0);

    /// <inheritdoc />
    public bool SupportsKeyboardBacklight =>
        _probe.DirectoryExists("/sys/class/leds") &&
        _probe.EnumerateDirectories("/sys/class/leds").Any(d =>
            Path.GetFileName(d).Contains("kbd_backlight", StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc />
    public bool SupportsBatteryManagement =>
        _probe.DirectoryExists("/sys/class/power_supply") &&
        _probe.EnumerateDirectories("/sys/class/power_supply").Any(d =>
            Path.GetFileName(d).StartsWith("BAT", StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc />
    public bool SupportsDisplayControl =>
        _probe.DirectoryExists("/sys/class/backlight") ||
        _probe.FileExists("/usr/bin/xrandr");

    /// <inheritdoc />
    public bool SupportsPowerProfile =>
        _probe.FileExists("/usr/bin/powerprofilesctl") || _probe.FileExists("/usr/sbin/tuned-adm");

    /// <inheritdoc />
    public bool SupportsSystemTelemetry => true;

    private bool HasDrmGpu()
    {
        foreach (var cardDir in _probe.EnumerateDirectories("/sys/class/drm"))
        {
            var name = Path.GetFileName(cardDir.TrimEnd('/'));
            if (name is null ||
                !name.StartsWith("card", StringComparison.Ordinal) ||
                name.Contains('-', StringComparison.Ordinal))
            {
                continue;
            }

            if (_probe.FileExists($"{cardDir.TrimEnd('/')}/device/vendor"))
                return true;
        }

        return false;
    }
}
