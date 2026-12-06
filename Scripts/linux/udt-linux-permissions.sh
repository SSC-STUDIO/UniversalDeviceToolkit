#!/bin/sh
# Universal Device Toolkit - grant the desktop user write access to the sysfs
# attributes the toolkit drives. Invoked at boot and from udev.
set -u

GROUP=video

fix() {
    [ -e "$1" ] || return 0
    chgrp "$GROUP" "$1" 2>/dev/null || true
    chmod 0664 "$1" 2>/dev/null || true
}

for led in /sys/class/leds/*kbd_backlight*/brightness; do
    fix "$led"
done

# Panel backlight brightness (CLI display-brightness control)
for node in /sys/class/backlight/*/brightness; do
    fix "$node"
done

# ideapad_laptop backend
for dir in /sys/bus/platform/drivers/ideapad_acpi/VPC2004:*; do
    for node in conservation_mode fan_mode fn_lock usb_charging camera_power; do
        fix "$dir/$node"
    done
done

# legion_laptop backend (LenovoLegionLinux)
for node in battery_conservation rapidcharge fan_maxspeed fan_fullspeed \
            fan_curve_enable fan_curve_data igpumode gsync overdrive touchpad \
            winkey thermalmode powermode powerchargemode lockfancontroller; do
    fix "/sys/devices/platform/legion/$node"
done

# power_supply percentage charge thresholds (machines whose firmware exposes
# them instead of a binary conservation switch)
for node in /sys/class/power_supply/BAT*/charge_control_start_threshold \
            /sys/class/power_supply/BAT*/charge_control_end_threshold; do
    fix "$node"
done

# ACPI platform_profile: the legacy firmware node and the platform-profile
# class device published by newer kernels are the same power-mode switch.
for node in /sys/firmware/acpi/platform_profile /sys/class/platform-profile/*/profile; do
    fix "$node"
done

# CPU frequency governor (CLI cpu-governor control). Policies are registered by
# the cpufreq driver at boot, before this script runs via the systemd unit.
for node in /sys/devices/system/cpu/cpufreq/policy*/scaling_governor \
            /sys/devices/system/cpu/cpu*/cpufreq/scaling_governor; do
    fix "$node"
done

exit 0
