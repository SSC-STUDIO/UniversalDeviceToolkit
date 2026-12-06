# Linux hardware support (experimental)

Linux is an experimental target. The Electron shell (`Apps/Electron`), the
portable Host (`Apps/Host` built with `-p:UDTWindows=false`) and the
cross-platform CLI (`Apps/CrossPlatformCLI`) run on Linux; the WebView2 shell
does not. Vendor controls that only exist as Windows WMI/EC APIs stay
unsupported everywhere else.

## Support matrix

| Surface | Linux backend | Status |
| --- | --- | --- |
| Power mode | ACPI `platform_profile` (legacy `/sys/firmware/acpi/platform_profile` and the newer `/sys/class/platform-profile/*/profile` class device), falling back from power-profiles-daemon (`powerprofilesctl`) / tuned (`tuned-adm`) | supported |
| Battery charge cap | `battery_conservation` (legion_laptop) or `charge_control_end_threshold` / `conservation_mode` (ideapad_laptop) | supported |
| Keyboard backlight | `/sys/class/leds/*kbd_backlight*/brightness` (Off/Low/High) | supported |
| Fn lock / USB charging | ideapad_laptop `fn_lock` / `usb_charging` | supported only while ideapad_laptop is bound |
| Temperatures, fans, GPU, battery telemetry | `/proc`, `/sys/class/hwmon`, `/sys/class/thermal`, `/sys/class/power_supply`, `nvidia-smi` | supported |
| Display brightness | `/sys/class/backlight` (CLI `set display-brightness`) | supported via CLI |
| CPU governor | `/sys/devices/system/cpu/*/cpufreq` (CLI) | supported via CLI once the sysfs permission helper has run; reported as available/read-only by `controls` and `doctor` until then |
| Fan mode (max/full speed) | legion_laptop `fan_maxspeed` / `fan_fullspeed` | interface exposed, firmware may reject the write |
| Fan curve editing | legion_laptop hwmon `pwm1_auto_point*` | not wired into the UI |
| RGB / per-key lighting | none | not available on Linux |
| Vantage disable, boot logo, God Mode WMI, Windows services | none | Windows only |

## Power mode backends

The portable Host and the CLI use the same fallback order: `powerprofilesctl`
(power-profiles-daemon), then `tuned-adm` (tuned), then the ACPI
`platform_profile` sysfs interface. A daemon CLI is probed before it is trusted,
because a distro package can be installed without the Python bindings it needs;
when the probe fails the tool falls back to ACPI instead of reporting the power
mode as unknown. This is the normal situation on Arch with
`power-profiles-daemon` installed but `python-gobject` missing, where
`powerprofilesctl` exits with a traceback.

The ACPI interface is writable directly as the desktop user once the permission
helper below has run, so no daemon is required. Newer kernels expose the same
firmware switch as a `platform-profile` class device; the Host reads the legacy
node first and falls back to the class device, and writes to whichever node is
available. A machine may advertise extra choices such as `custom`; the Host and
CLI report the kernel-advertised list instead of assuming only the three
power-profiles-daemon profiles.

## Prerequisites

- A .NET 10 SDK and Node.js for local builds. PowerShell is not required:
  the shipping Host prune falls back to a POSIX shell script on Linux.
  Packaging additionally needs the Electron build dependencies (`npm ci` once);
  see [DEPLOYMENT.md](DEPLOYMENT.md#experimental-linux-builds).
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
device, the ACPI `platform-profile` class device, the keyboard backlight LED, or
a battery is (re)registered, granting `0664` to the `video` group. Nothing runs
as root afterwards: the Host and CLI write sysfs directly as the desktop user.

Covered nodes:

- keyboard backlight `brightness` and every `/sys/class/backlight/*/brightness`
- battery `charge_control_start_threshold` / `charge_control_end_threshold`
  when the firmware exposes percentage thresholds instead of a conservation switch
- legion_laptop: `battery_conservation`, `fan_maxspeed`, `fan_fullspeed`,
  `thermalmode`, `powermode`, `powerchargemode`, ...
- ideapad_laptop: `conservation_mode`, `fan_mode`, `fn_lock`, `usb_charging`,
  `camera_power` while that driver is bound
- ACPI `platform_profile`: the legacy `/sys/firmware/acpi/platform_profile` node
  and `/sys/class/platform-profile/*/profile` (the class device is root-owned
  until the helper runs)
- CPU frequency governor: `/sys/devices/system/cpu/cpufreq/policy*/scaling_governor`

Re-apply manually after changing the module, after a kernel upgrade that
re-registers the platform devices, or after a suspend/resume cycle:

```sh
sudo /usr/local/lib/udt/udt-linux-permissions.sh
```

## Verifying a machine

```sh
udt profile                                                 # active profile, choices, writability
udt status                                                  # identity, telemetry, power, brightness
udt controls                                                # control surface and writability
udt doctor                                                  # aggregated readiness checks
cat /sys/firmware/acpi/platform_profile                     # power mode (legacy node)
cat /sys/class/platform-profile/*/profile                   # power mode (newer kernels)
cat /sys/devices/platform/legion/hwmon/hwmon*/fan1_input    # fan RPM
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
- `powerprofilesctl` may be installed but broken (missing `python-gobject`);
  the power mode falls back to ACPI in that case. If neither a working daemon
  nor an ACPI `platform_profile` node exists, the power mode is reported as
  unsupported rather than guessed.
- CPU governor writes rely on the sysfs permission helper; without it the sysfs
  node stays `root:root`, so the CLI reports the governor as available but
  read-only (with a hint to run `Scripts/linux/udt-linux-permissions.sh`) and
  refuses to attempt the write.
- Linux support has no CI coverage on real hardware. Treat every control as
  best-effort and verify against the sysfs nodes listed above.
