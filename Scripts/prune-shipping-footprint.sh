#!/usr/bin/env bash
# POSIX fallback for Scripts/Prune-ShippingFootprint.ps1.
#
# Shipping publishes run this after `dotnet publish` to drop debug symbols,
# debugger/daemon artifacts and unsupported satellite cultures so the packaged
# payload matches the footprint budgets audited by
# Apps/Electron/scripts/package-footprint.mjs. Linux/macOS build hosts often
# have no PowerShell; when `pwsh` is available this script delegates to the
# canonical PowerShell implementation, otherwise it mirrors its behaviour.
set -euo pipefail

payload=""
runtime_identifier="linux-x64"
allowed_cultures=""

while [ "$#" -gt 0 ]; do
    case "$1" in
        -PayloadPath|--payload-path)
            payload="${2:-}"
            shift 2
            ;;
        -RuntimeIdentifier|--runtime-identifier)
            runtime_identifier="${2:-}"
            shift 2
            ;;
        -AllowedCultures|--allowed-cultures)
            allowed_cultures="${2:-}"
            shift 2
            ;;
        -h|--help)
            echo "Usage: $0 -PayloadPath <dir> [-RuntimeIdentifier <rid>] [-AllowedCultures <semicolon-list>]"
            exit 0
            ;;
        *)
            echo "Unknown argument: $1" >&2
            exit 2
            ;;
    esac
done

# MSBuild may pass a quoted/trailing-separator path.
payload="${payload%\"}"
payload="${payload#\"}"
payload="${payload%/}"
payload="${payload%\\}"
if [ -n "$payload" ] && [ -d "$payload" ]; then
    payload="$(cd "$payload" && pwd)"
fi
if [ -z "$payload" ] || [ ! -d "$payload" ]; then
    echo "Shipping payload directory not found: ${payload:-<empty>}" >&2
    exit 1
fi

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# Prefer the canonical PowerShell implementation where PowerShell exists (CI).
if command -v pwsh >/dev/null 2>&1; then
    exec pwsh -NoProfile -ExecutionPolicy Bypass -File "$script_dir/Prune-ShippingFootprint.ps1" \
        -PayloadPath "$payload" \
        -RuntimeIdentifier "$runtime_identifier" \
        -AllowedCultures "$allowed_cultures"
fi

allowed="$(printf '%s' "$allowed_cultures" | tr ';' '\n' | tr -d ' \t\r' | tr '[:upper:]' '[:lower:]' | sed '/^$/d')"

removed_pdbs=0
while IFS= read -r -d '' pdb; do
    rm -f "$pdb"
    echo "Pruned debug symbol: $pdb"
    removed_pdbs=$((removed_pdbs + 1))
done < <(find "$payload" -type f -name '*.pdb' -print0)

removed_debug_artifacts=0
while IFS= read -r -d '' artifact; do
    name="$(basename "$artifact")"
    lower="$(printf '%s' "$name" | tr '[:upper:]' '[:lower:]')"
    remove=0
    case "$lower" in
        createdump|createdump.exe|mscordbi.dll|libmscordbi.so|libmscordbi.dylib|\
        dbgshim.dll|libdbgshim.so|libdbgshim.dylib|\
        libmonoposixhelper.dll|libmonoposixhelper.so|mono.posix.netstandard.dll)
            remove=1
            ;;
        mscordaccore*|libmscordaccore*|microsoft.diasymreader.native*)
            remove=1
            ;;
        *.xml)
            if [ -f "${artifact%.xml}.dll" ]; then
                remove=1
            fi
            ;;
    esac
    if [ "$remove" -eq 1 ]; then
        rm -f "$artifact"
        echo "Pruned debug artifact: $artifact"
        removed_debug_artifacts=$((removed_debug_artifacts + 1))
    fi
done < <(find "$payload" -type f -print0)

if [ "$runtime_identifier" = "win-x64" ]; then
    for native_dir in x86 arm64; do
        if [ -d "$payload/$native_dir" ]; then
            rm -rf "$payload/$native_dir"
            echo "Pruned native folder: $native_dir"
        fi
    done
fi

kept=0
removed=0
for directory in "$payload"/*/; do
    [ -d "$directory" ] || continue
    shopt -s nullglob
    satellites=("$directory"*.resources.dll)
    shopt -u nullglob
    if [ "${#satellites[@]}" -eq 0 ]; then
        continue
    fi
    culture="$(basename "${directory%/}" | tr '[:upper:]' '[:lower:]')"
    if [ -n "$allowed" ] && ! printf '%s\n' "$allowed" | grep -qx -- "$culture"; then
        rm -rf "$directory"
        echo "Pruned satellite culture: $(basename "${directory%/}")"
        removed=$((removed + 1))
    else
        kept=$((kept + 1))
    fi
done

echo "Shipping footprint prune complete. rid=$runtime_identifier pdb=$removed_pdbs debug-artifacts=$removed_debug_artifacts satellites-kept=$kept satellites-removed=$removed root=$payload"
