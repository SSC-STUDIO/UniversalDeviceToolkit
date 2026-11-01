#!/bin/sh
# Installs the Linux hardware-control plumbing used by Universal Device Toolkit:
#   * udev rule + systemd unit granting the desktop user write access to the
#     sysfs attributes the Host and CLI drive;
#   * optional legion_laptop DKMS module (LenovoLegionLinux) for fan tachometers
#     and the Legion-specific controls.
#
# Usage: sudo ./install-linux-hardware.sh [--with-legion-module <source-dir>]
set -eu

SCRIPT_DIR=$(cd "$(dirname "$0")" && pwd)
WITH_MODULE_SOURCE=""

while [ $# -gt 0 ]; do
    case "$1" in
        --with-legion-module)
            WITH_MODULE_SOURCE=${2:?missing kernel module source directory}
            shift 2
            ;;
        *)
            echo "Unknown argument: $1" >&2
            exit 2
            ;;
    esac
done

install -d -m 0755 /usr/local/lib/udt
install -m 0755 "$SCRIPT_DIR/udt-linux-permissions.sh" /usr/local/lib/udt/udt-linux-permissions.sh
install -m 0644 "$SCRIPT_DIR/70-udt-linux.rules" /etc/udev/rules.d/70-udt-linux.rules
install -m 0644 "$SCRIPT_DIR/udt-linux-permissions.service" /etc/systemd/system/udt-linux-permissions.service

if [ -n "$WITH_MODULE_SOURCE" ]; then
    VERSION=1.0.0
    rm -rf "/usr/src/LenovoLegionLinux-$VERSION"
    cp -a "$WITH_MODULE_SOURCE" "/usr/src/LenovoLegionLinux-$VERSION"
    sed -i "s/DKMS_VERSION/$VERSION/" "/usr/src/LenovoLegionLinux-$VERSION/dkms.conf"
    dkms add -m LenovoLegionLinux -v "$VERSION"
    dkms build -m LenovoLegionLinux -v "$VERSION"
    dkms install -m LenovoLegionLinux -v "$VERSION" --force
    printf 'blacklist ideapad_laptop\n' > /etc/modprobe.d/legion-laptop.conf
fi

udevadm control --reload-rules
systemctl daemon-reload
systemctl enable --now udt-linux-permissions.service
/usr/local/lib/udt/udt-linux-permissions.sh

echo "Linux hardware plumbing installed."
