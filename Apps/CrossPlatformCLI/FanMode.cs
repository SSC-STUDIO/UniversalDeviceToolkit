using System.Globalization;

/// <summary>
/// Fan mode surface for Linux. The out-of-tree legion_laptop module publishes
/// two firmware toggles (<c>fan_maxspeed</c>, <c>fan_fullspeed</c>); this reader
/// reports the active one so the CLI can switch between auto, max and full.
/// </summary>
internal sealed record FanModeStatus(
    string Source,
    string ActiveMode,
    bool CanSet,
    string[] Notes)
{
    public static FanModeStatus Unknown(string source, params string[] notes) =>
        new(source, "unknown", false, notes);
}

internal sealed class FanModeReader(IFileSystem fileSystem)
{
    private const string LegionRoot = "/sys/devices/platform/legion";

    public FanModeStatus Read()
    {
        if (!OperatingSystem.IsLinux())
            return FanModeStatus.Unknown("runtime", "Fan mode control is only implemented for Linux.");

        var maxSpeed = ReadFlag(Combine(LegionRoot, "fan_maxspeed"));
        var fullSpeed = ReadFlag(Combine(LegionRoot, "fan_fullspeed"));
        if (maxSpeed is null && fullSpeed is null)
        {
            return FanModeStatus.Unknown(
                "linux-legion",
                "No fan mode interface was found (legion_laptop not loaded).");
        }

        var mode = fullSpeed == 1
            ? "full"
            : maxSpeed == 1
                ? "max"
                : "auto";

        return new FanModeStatus("linux-legion", mode, true, []);
    }

    private int? ReadFlag(string path)
    {
        var text = fileSystem.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(text))
            return null;

        return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }

    private static string Combine(string root, string name) => root.TrimEnd('/') + "/" + name;
}

internal sealed class FanModeWriter(
    IFileSystem fileSystem,
    ICommandResultRunner commandRunner,
    CrossPlatformControlPlatform platform = CrossPlatformControlPlatform.Auto)
{
    private const string LegionRoot = "/sys/devices/platform/legion";

    public HardwareControlSetResult SetMode(string value)
    {
        var mode = value.Trim().ToLowerInvariant();
        if (mode is not ("auto" or "max" or "full"))
        {
            return new HardwareControlSetResult(
                false,
                "fan-mode",
                value,
                "Fan mode must be one of: auto, max, full.");
        }

        if (!ResolveLinux())
        {
            return new HardwareControlSetResult(
                false,
                "fan-mode",
                value,
                "Fan mode control is only implemented for Linux.");
        }

        var status = new FanModeReader(fileSystem).Read();
        if (!status.CanSet)
        {
            return new HardwareControlSetResult(
                false,
                "fan-mode",
                value,
                status.Notes.FirstOrDefault() ?? "No fan mode interface was found.");
        }

        var maxSpeed = mode == "max" ? "1" : "0";
        var fullSpeed = mode == "full" ? "1" : "0";
        var command = $"printf %s {maxSpeed} > {Quote($"{LegionRoot}/fan_maxspeed")} && " +
                      $"printf %s {fullSpeed} > {Quote($"{LegionRoot}/fan_fullspeed")}";
        var result = commandRunner.RunResult("sh", "-c", command);
        if (!result.Succeeded)
            return new HardwareControlSetResult(false, "fan-mode", mode, result.GetSummary());

        // Some Legion firmware exposes the WMI toggles but silently ignores
        // them; report the read-back instead of a false success.
        var applied = new FanModeReader(fileSystem).Read().ActiveMode;
        return string.Equals(applied, mode, StringComparison.Ordinal)
            ? new HardwareControlSetResult(true, "fan-mode", mode, $"Fan mode set to {mode}.")
            : new HardwareControlSetResult(
                false,
                "fan-mode",
                mode,
                $"The firmware did not accept the fan mode change (reported '{applied}'). This model may not expose writable fan modes.");
    }

    private bool ResolveLinux() => platform switch
    {
        CrossPlatformControlPlatform.Linux => true,
        CrossPlatformControlPlatform.Auto => OperatingSystem.IsLinux(),
        _ => false
    };

    private static string Quote(string value) => "'" + value.Replace("'", "'\\''", StringComparison.Ordinal) + "'";
}
