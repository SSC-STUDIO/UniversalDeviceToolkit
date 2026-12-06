using UniversalDeviceToolkit.Abstractions.Platform;
using UniversalDeviceToolkit.Platform.Linux.Hardware;

namespace UniversalDeviceToolkit.Platform.Linux;

/// <summary>
/// Linux implementation of <see cref="IPlatformServices"/>.
/// Detects feature availability by probing well-known sysfs / procfs paths and CLI tools.
/// </summary>
public sealed class LinuxPlatformServices : IPlatformServices
{
    private const string PowerProfilesCtlPath = "/usr/bin/powerprofilesctl";
    private const string TunedAdmPath = "/usr/sbin/tuned-adm";
    private const string ClassProfileFileName = "profile";
    private const string ClassDeviceNamePrefix = "platform-profile";

    private readonly IPlatformProbe _probe;
    private readonly IPlatformCommandRunner _commandRunner;
    private readonly Lazy<bool> _powerProfilesCtlUsable;
    private readonly Lazy<bool> _tunedAdmUsable;

    public LinuxPlatformServices(IPlatformProbe? probe = null, IPlatformCommandRunner? commandRunner = null)
    {
        _probe = probe ?? new PhysicalPlatformProbe();
        _commandRunner = commandRunner ?? new ProcessPlatformCommandRunner();
        _powerProfilesCtlUsable = new Lazy<bool>(() => ProbeCommand(PowerProfilesCtlPath, "get"));
        _tunedAdmUsable = new Lazy<bool>(() => ProbeCommand(TunedAdmPath, "active"));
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
    /// <remarks>
    /// The ACPI <c>platform_profile</c> sysfs interface needs no userspace
    /// daemon and is what the Host/CLI actually drive, so its presence alone is
    /// enough. A shipped <c>powerprofilesctl</c> binary is not proof the daemon
    /// works (missing Python bindings, stopped service): the daemon backends are
    /// probed once before they are trusted, and a broken binary does not count
    /// as support.
    /// </remarks>
    public bool SupportsPowerProfile =>
        HasAcpiPlatformProfile() ||
        (_probe.FileExists(PowerProfilesCtlPath) && _powerProfilesCtlUsable.Value) ||
        (_probe.FileExists(TunedAdmPath) && _tunedAdmUsable.Value);

    /// <inheritdoc />
    public bool SupportsSystemTelemetry => true;

    private bool HasAcpiPlatformProfile() =>
        _probe.FileExists(LinuxPlatformProfile.ProfilePath) ||
        _probe.EnumerateDirectories(LinuxPlatformProfile.ClassRoot).Any(directory =>
        {
            var name = Path.GetFileName(directory.TrimEnd('/'));
            return name is not null &&
                   name.StartsWith(ClassDeviceNamePrefix, StringComparison.OrdinalIgnoreCase) &&
                   _probe.FileExists($"{directory.TrimEnd('/')}/{ClassProfileFileName}");
        });

    private bool ProbeCommand(string executable, params string[] arguments)
    {
        var result = _commandRunner.Run(executable, arguments);
        return result.Succeeded && !string.IsNullOrWhiteSpace(result.StandardOutput);
    }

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
