#if !WINDOWS
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using UniversalDeviceToolkit.Abstractions.Hardware;
using UniversalDeviceToolkit.Lib;
#if LINUX
using UniversalDeviceToolkit.Platform.Linux.Hardware;
using UniversalDeviceToolkit.Platform.Linux.IO;
#endif

namespace UniversalDeviceToolkit.Host.Rpc;

/// <summary>
/// Portable feature surface: only backends that exist on this OS are reported
/// as supported. Lenovo EC / WMI / vendor lighting stay unsupported.
/// </summary>
internal static class PortableFeatureSupport
{
    public static bool IsSupported(string feature) => feature switch
    {
        "powerMode" => PowerProvider() is { IsAvailable: true },
        "battery" => ChargeThresholdAvailable() || ConservationModeAvailable(),
        "whiteKeyboard" => WhiteKeyboardAvailable(),
        "fnLock" => FnLockAvailable(),
        "alwaysOnUsb" => UsbChargingAvailable(),
        _ => false
    };

    public static string StateType(string feature) => feature switch
    {
        "powerMode" => "PowerModeState",
        "battery" => "BatteryState",
        "whiteKeyboard" => "WhiteKeyboardBacklightState",
        "fnLock" => "FnLockState",
        "alwaysOnUsb" => "AlwaysOnUSBState",
        _ => "Unsupported"
    };

    public static Task<BridgeResult> GetStatesAsync(string feature, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (feature == "powerMode")
        {
            var provider = PowerProvider();
            if (provider is not { IsAvailable: true })
                return Task.FromResult(Unsupported());
            var states = provider.GetAvailableProfiles()
                .Select(MapPowerProfileToState)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            if (states.Length == 0)
                states = ["Quiet", "Balance", "Performance"];
            return Task.FromResult(BridgeResult.Ok(new { states }));
        }

        if (feature == "battery")
        {
            if (!ChargeThresholdAvailable() && !ConservationModeAvailable())
                return Task.FromResult(Unsupported());
            return Task.FromResult(BridgeResult.Ok(new { states = new[] { "Conservation", "Normal" } }));
        }

        if (feature == "whiteKeyboard")
        {
            if (!WhiteKeyboardAvailable())
                return Task.FromResult(Unsupported());
            var states = WhiteKeyboardLevels();
            return Task.FromResult(BridgeResult.Ok(new { states }));
        }

        if (feature == "fnLock")
        {
            if (!FnLockAvailable())
                return Task.FromResult(Unsupported());
            return Task.FromResult(BridgeResult.Ok(new { states = new[] { "Off", "On" } }));
        }

        if (feature == "alwaysOnUsb")
        {
            if (!UsbChargingAvailable())
                return Task.FromResult(Unsupported());
            return Task.FromResult(BridgeResult.Ok(new { states = new[] { "Off", "OnAlways" } }));
        }

        return Task.FromResult(Unsupported());
    }

    public static Task<BridgeResult> GetStateAsync(string feature, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (feature == "powerMode")
        {
            var provider = PowerProvider();
            if (provider is not { IsAvailable: true })
                return Task.FromResult(Unsupported());
            var active = provider.GetActiveProfile();
            if (string.IsNullOrWhiteSpace(active))
                return Task.FromResult(BridgeResult.Error(BridgeErrorCodes.InternalError, "No active Linux power profile was reported."));
            return Task.FromResult(BridgeResult.Ok(new { state = MapPowerProfileToState(active) }));
        }

        if (feature == "battery")
        {
            var batteryState = GetBatteryState();
            return batteryState is null
                ? Task.FromResult(Unsupported())
                : Task.FromResult(BridgeResult.Ok(new { state = batteryState }));
        }

        if (feature == "whiteKeyboard")
        {
            if (!WhiteKeyboardAvailable())
                return Task.FromResult(Unsupported());
            var level = GetWhiteKeyboardState();
            return level is null
                ? Task.FromResult(Unsupported())
                : Task.FromResult(BridgeResult.Ok(new { state = level }));
        }

        if (feature == "fnLock")
        {
            if (!FnLockAvailable())
                return Task.FromResult(Unsupported());
            var fnLock = GetFnLockState();
            return fnLock is null
                ? Task.FromResult(Unsupported())
                : Task.FromResult(BridgeResult.Ok(new { state = fnLock }));
        }

        if (feature == "alwaysOnUsb")
        {
            if (!UsbChargingAvailable())
                return Task.FromResult(Unsupported());
            var usb = GetUsbChargingState();
            return usb is null
                ? Task.FromResult(Unsupported())
                : Task.FromResult(BridgeResult.Ok(new { state = usb }));
        }

        return Task.FromResult(Unsupported());
    }

    public static async Task<BridgeResult> SetStateAsync(string feature, JsonElement parameters, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!parameters.TryGetProperty("state", out var stateProp))
            return BridgeResult.Error(BridgeErrorCodes.InvalidParams, "Missing 'state' parameter.");

        var state = stateProp.ValueKind == JsonValueKind.String
            ? stateProp.GetString()
            : stateProp.GetRawText();
        if (string.IsNullOrWhiteSpace(state))
            return BridgeResult.Error(BridgeErrorCodes.InvalidParams, "Feature state must be a non-empty string.");

        if (feature == "powerMode")
        {
            var provider = PowerProvider();
            if (provider is not { IsAvailable: true })
                return Unsupported();

            var profile = MapStateToPowerProfile(state, provider.GetAvailableProfiles());
            if (profile is null)
            {
                return BridgeResult.Error(
                    BridgeErrorCodes.InvalidParams,
                    $"Power profile '{state}' is not available on this system.");
            }

            await provider.SetActiveProfileAsync(profile).ConfigureAwait(false);
            var applied = provider.GetActiveProfile();
            var expected = MapPowerProfileToState(profile);
            var actual = applied is null ? null : MapPowerProfileToState(applied);
            if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(applied, profile, StringComparison.OrdinalIgnoreCase))
            {
                return BridgeResult.Error(
                    BridgeErrorCodes.InternalError,
                    "Power profile change did not persist.");
            }

            return BridgeResult.Ok(new { ok = true });
        }

        if (feature == "battery")
            return SetBatteryState(state);

        if (feature == "whiteKeyboard")
            return SetWhiteKeyboardState(state);

        if (feature == "fnLock")
            return SetFnLockState(state);

        if (feature == "alwaysOnUsb")
            return SetUsbChargingState(state);

        return Unsupported();
    }

    private static IPowerProfileProvider? PowerProvider() =>
        IoCContainer.TryResolve<IPowerProfileProvider>();

    private static bool ChargeThresholdAvailable() =>
#if LINUX
        LinuxPowerSupplyReader.ReadChargeThreshold(PhysicalLinuxFileSystem.Instance) is not null;
#else
        false;
#endif

#if LINUX
    private static bool ConservationModeAvailable() =>
        LinuxIdeapadControl.SupportsConservationMode || LinuxLegionControl.SupportsBatteryConservation;

    private static bool WhiteKeyboardAvailable() => LinuxKeyboardBacklight.IsAvailable;

    private static bool FnLockAvailable() => LinuxIdeapadControl.SupportsFnLock;

    private static bool UsbChargingAvailable() => LinuxIdeapadControl.SupportsUsbCharging;

    private static string[] WhiteKeyboardLevels()
    {
        var max = LinuxKeyboardBacklight.ReadMaxBrightness();
        return max <= 1 ? ["Off", "High"] : ["Off", "Low", "High"];
    }

    private static string? GetBatteryState()
    {
        var threshold = LinuxPowerSupplyReader.ReadChargeThreshold(PhysicalLinuxFileSystem.Instance);
        if (threshold?.EndPercent is not null)
            return threshold.EndPercent.Value <= 80 ? "Conservation" : "Normal";

        var conservation = LinuxIdeapadControl.ReadConservationMode() ??
            LinuxLegionControl.ReadBatteryConservation();
        return conservation switch
        {
            1 => "Conservation",
            0 => "Normal",
            _ => null
        };
    }

    private static string? GetWhiteKeyboardState()
    {
        var brightness = LinuxKeyboardBacklight.ReadBrightness();
        if (brightness is null)
            return null;
        if (brightness.Value <= 0)
            return "Off";

        var max = LinuxKeyboardBacklight.ReadMaxBrightness();
        return max <= 1 || brightness.Value >= max ? "High" : "Low";
    }

    private static string? GetFnLockState() => LinuxIdeapadControl.ReadFnLock() switch
    {
        1 => "On",
        0 => "Off",
        _ => null
    };

    private static string? GetUsbChargingState() => LinuxIdeapadControl.ReadUsbCharging() switch
    {
        1 => "OnAlways",
        0 => "Off",
        _ => null
    };

    private static BridgeResult SetBatteryState(string state)
    {
        if (ChargeThresholdAvailable())
        {
            var percent = state.Equals("Conservation", StringComparison.OrdinalIgnoreCase) ? 80
                : state.Equals("Normal", StringComparison.OrdinalIgnoreCase) ? 100
                : (int?)null;
            if (percent is null)
            {
                return BridgeResult.Error(
                    BridgeErrorCodes.InvalidParams,
                    "Linux battery charge threshold supports Conservation or Normal.");
            }

            return LinuxPowerSupplyReader.TryWriteChargeEndThreshold(
                PhysicalLinuxFileSystem.Instance,
                percent.Value,
                out var thresholdError)
                ? BridgeResult.Ok(new { ok = true })
                : BridgeResult.Error(
                    BridgeErrorCodes.InternalError,
                    thresholdError ?? "Failed to write charge_control_end_threshold.");
        }

        if (ConservationModeAvailable())
        {
            string? conservationError = null;
            if (!state.Equals("Conservation", StringComparison.OrdinalIgnoreCase) &&
                !state.Equals("Normal", StringComparison.OrdinalIgnoreCase))
            {
                return BridgeResult.Error(
                    BridgeErrorCodes.InvalidParams,
                    "Linux battery conservation mode supports Conservation or Normal.");
            }

            var enableConservation = state.Equals("Conservation", StringComparison.OrdinalIgnoreCase);
            var written = LinuxIdeapadControl.SupportsConservationMode
                ? LinuxIdeapadControl.TryWriteConservationMode(enableConservation, out conservationError)
                : LinuxLegionControl.TryWriteBatteryConservation(enableConservation, out conservationError);
            return written
                ? BridgeResult.Ok(new { ok = true })
                : BridgeResult.Error(
                    BridgeErrorCodes.InternalError,
                    conservationError ?? "Failed to write the battery conservation mode.");
        }

        return Unsupported();
    }

    private static BridgeResult SetWhiteKeyboardState(string state)
    {
        if (!WhiteKeyboardAvailable())
            return Unsupported();

        var max = LinuxKeyboardBacklight.ReadMaxBrightness();
        var brightness = state.ToLowerInvariant() switch
        {
            "off" => 0,
            "low" => max <= 1 ? max : 1,
            "high" => max,
            "on" => max,
            _ => (int?)null
        };
        if (brightness is null)
        {
            return BridgeResult.Error(
                BridgeErrorCodes.InvalidParams,
                "Linux keyboard backlight supports Off, Low or High.");
        }

        return LinuxKeyboardBacklight.TryWriteBrightness(brightness.Value, out var error)
            ? BridgeResult.Ok(new { ok = true })
            : BridgeResult.Error(BridgeErrorCodes.InternalError, error ?? "Failed to write kbd_backlight.");
    }

    private static BridgeResult SetFnLockState(string state)
    {
        if (!FnLockAvailable())
            return Unsupported();

        var on = state.ToLowerInvariant() switch
        {
            "on" => true,
            "off" => false,
            _ => (bool?)null
        };
        if (on is null)
        {
            return BridgeResult.Error(
                BridgeErrorCodes.InvalidParams,
                "Linux Fn lock supports On or Off.");
        }

        return LinuxIdeapadControl.TryWriteFnLock(on.Value, out var error)
            ? BridgeResult.Ok(new { ok = true })
            : BridgeResult.Error(BridgeErrorCodes.InternalError, error ?? "Failed to write fn_lock.");
    }

    private static BridgeResult SetUsbChargingState(string state)
    {
        if (!UsbChargingAvailable())
            return Unsupported();

        var on = state.ToLowerInvariant() switch
        {
            "off" => false,
            "onalways" or "onwhensleeping" or "on" => true,
            _ => (bool?)null
        };
        if (on is null)
        {
            return BridgeResult.Error(
                BridgeErrorCodes.InvalidParams,
                "Linux USB charging supports Off or OnAlways.");
        }

        return LinuxIdeapadControl.TryWriteUsbCharging(on.Value, out var error)
            ? BridgeResult.Ok(new { ok = true })
            : BridgeResult.Error(BridgeErrorCodes.InternalError, error ?? "Failed to write usb_charging.");
    }
#else
    private static bool ConservationModeAvailable() => false;

    private static bool WhiteKeyboardAvailable() => false;

    private static bool FnLockAvailable() => false;

    private static bool UsbChargingAvailable() => false;

    private static string? GetBatteryState() => null;

    private static string? GetWhiteKeyboardState() => null;

    private static string? GetFnLockState() => null;

    private static string? GetUsbChargingState() => null;

    private static BridgeResult SetBatteryState(string state) => Unsupported();

    private static BridgeResult SetWhiteKeyboardState(string state) => Unsupported();

    private static BridgeResult SetFnLockState(string state) => Unsupported();

    private static BridgeResult SetUsbChargingState(string state) => Unsupported();
#endif

    internal static string MapPowerProfileToState(string profile)
    {
        if (Contains(profile, "power-saver", "powersave", "power_saver", "quiet", "saver", "eco"))
            return "Quiet";
        if (Contains(profile, "performance", "high", "turbo"))
            return "Performance";
        if (Contains(profile, "balance", "balanced", "mid"))
            return "Balance";
        return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(profile.Replace('-', ' ').Replace('_', ' '));
    }

    internal static string? MapStateToPowerProfile(string state, IReadOnlyList<string> profiles)
    {
        var exact = profiles.FirstOrDefault(profile => profile.Equals(state, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact;

        var mapped = profiles.FirstOrDefault(profile =>
            MapPowerProfileToState(profile).Equals(state, StringComparison.OrdinalIgnoreCase));
        return mapped;
    }

    private static bool Contains(string value, params string[] tokens) =>
        tokens.Any(token => value.Contains(token, StringComparison.OrdinalIgnoreCase));

    private static BridgeResult Unsupported() =>
        BridgeResult.Error(
            BridgeErrorCodes.FeatureNotSupported,
            "This hardware feature is not available on this platform.");
}
#endif
