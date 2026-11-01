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

fix /sys/firmware/acpi/platform_profile

exit 0
