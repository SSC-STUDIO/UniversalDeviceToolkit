# Linux hardware support (experimental)

Linux is an experimental target. The Electron shell (`Apps/Electron`), the
portable Host (`Apps/Host` built with `-p:UDTWindows=false`) and the
cross-platform CLI (`Apps/CrossPlatformCLI`) run on Linux; the WebView2 shell
does not. Vendor controls that only exist as Windows WMI/EC APIs stay
unsupported everywhere else.

## Support matrix

| Surface | Linux backend | Status |
| --- | --- | --- |
| Power mode | ACPI `platform_profile` (falls back from power-profiles-daemon/tuned) | supported |
| Battery charge cap | `battery_conservation` (legion_laptop) or `charge_control_end_threshold` / `conservation_mode` (ideapad_laptop) | supported |
| Keyboard backlight | `/sys/class/leds/*kbd_backlight*/brightness` (Off/Low/High) | supported |
| Fn lock / USB charging | ideapad_laptop `fn_lock` / `usb_charging` | supported only while ideapad_laptop is bound |
| Temperatures, fans, GPU, battery telemetry | `/proc`, `/sys/class/hwmon`, `/sys/class/thermal`, `/sys/class/power_supply`, `nvidia-smi` | supported |
| Display brightness | `/sys/class/backlight` (CLI `set display-brightness`) | supported via CLI |
| CPU governor | `/sys/devices/system/cpu/*/cpufreq` (CLI) | supported via CLI |
| Fan mode (max/full speed) | legion_laptop `fan_maxspeed` / `fan_fullspeed` | interface exposed, firmware may reject the write |
| Fan curve editing | legion_laptop hwmon `pwm1_auto_point*` | not wired into the UI |
| RGB / per-key lighting | none | not available on Linux |
| Vantage disable, boot logo, God Mode WMI, Windows services | none | Windows only |

## Prerequisites

- Kernel headers for the running kernel (`dkms` needs them to build).
- `CONFIG_ACPI_WMI` (default on Arch/Fedora/Ubuntu).
- Group membership: the desktop user must be in the `video` group.

## Setup

1. Install the sysfs permission helpers (udev rule + systemd unit):

   ```sh
   sudo ./Scripts/linux/install-linux-hardware.sh
   ```

2. Optional, Lenovo Legion/IdeaPad only: install the out-of-tree
   [LenovoLegionLinux](https://github.com/johnfanv2/LenovoLegionLinux) module.
   It replaces `ideapad_laptop` (both drivers claim the same ACPI device) and
   adds fan tachometers, CPU power limits and the MUX switch.

   ```sh
   git clone --depth 1 https://github.com/johnfanv2/LenovoLegionLinux /tmp/lll
   sudo ./Scripts/linux/install-linux-hardware.sh --with-legion-module /tmp/lll/kernel_module
   ```

   The script registers the module with DKMS (kernel upgrades rebuild it) and
   writes `/etc/modprobe.d/legion-laptop.conf` with `blacklist ideapad_laptop`.

   Trade-off: after the switch the ideapad-only nodes (`fn_lock`,
   `usb_charging`, `camera_power`) disappear, so those dashboard cards report
   unsupported. Fan tachometers and the Legion power limits only exist with
   `legion_laptop`.

## Permission model

The controlled attributes are `0644 root:root` by default, so an unprivileged
Host cannot write them. `Scripts/linux/udt-linux-permissions.sh` runs at boot
(`udt-linux-permissions.service`) and from udev whenever the Lenovo platform
device or the keyboard backlight LED is (re)registered, granting `0664` to the
`video` group. Nothing runs as root afterwards: the Host and CLI write sysfs
directly as the desktop user.

Re-apply manually after changing the module or after a suspend/resume cycle:

```sh
sudo /usr/local/lib/udt/udt-linux-permissions.sh
```

## Verifying a machine

```sh
udt status                                                  # identity, telemetry, power, brightness
udt controls                                                # control surface and writability
cat /sys/devices/platform/legion/hwmon/hwmon*/fan1_input    # fan RPM
cat /sys/firmware/acpi/platform_profile                     # power mode
dkms status | grep -i legion                                # module state
```

## Known limitations

- `fan_maxspeed` / `fan_fullspeed` are exposed by legion_laptop on many models,
  but some firmware silently ignores the WMI write. The CLI verifies the
  read-back and reports the rejection instead of a false success (observed on
  Legion Y9000P IRX9 / `83DF`, BIOS `N0CN99WW`).
- Custom fan curves (`pwm1_auto_point*`) are not surfaced by the app; use
  LenovoLegionLinux's own GUI or write the points manually.
- The shared renderer still hides Windows-only cards based on Host capability
  flags; no Linux-only pages are added.
- Linux support has no CI coverage on real hardware. Treat every control as
  best-effort and verify against the sysfs nodes listed above.
