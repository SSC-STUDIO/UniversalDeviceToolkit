# English promotion copy

Historical verification snapshot (2026-09-12): **v6.1.1** was the latest stable release at that time.

Templates updated for the **v6.1.7** release dated 2026-12-21. Choose the default WebView2 Windows installer from [GitHub Releases](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/releases/latest) or Scoop (`SSC-STUDIO/scoop-bucket`). v6.1.7 also ships a separate Electron compatibility installer and experimental unsigned Linux x64 AppImage/DEB packages. All packages are **unsigned**; verify downloaded files against the attached SHA256 manifests. winget submission is pending review at `microsoft/winget-pkgs#513168`. These templates disclose the maintainer's role.

## One line

I maintain UDT, a GPL-3.0 Windows toolkit (plus experimental Linux AppImage/DEB) for power modes, keyboard lighting and battery care on supported Lenovo Legion and LOQ laptops.

## Short post

I maintain Universal Device Toolkit (UDT), an independent GPL-3.0 continuation of Lenovo Legion Toolkit. Manage power modes, RGB, GPU modes and battery care with no account or telemetry. v6.1.7 offers WebView2 + Electron compatibility installers on Windows, a live Scoop bucket (`SSC-STUDIO/scoop-bucket`), and experimental Linux x64 AppImage/DEB builds via sysfs:
https://github.com/SSC-STUDIO/UniversalDeviceToolkit

## Reddit or a relevant hardware community

**Title:** I maintain UDT, an open-source Legion / LOQ hardware toolkit (Windows + experimental Linux AppImage/DEB)

**Body:**

I'm the maintainer of Universal Device Toolkit (UDT), an independent GPL-3.0 continuation of Lenovo Legion Toolkit. I'd appreciate real-hardware feedback from Legion / LOQ / IdeaPad Gaming owners.

UDT brings power modes, keyboard lighting, GPU modes and battery care into one interface. Available controls depend on the model, firmware and drivers; unsupported controls stay hidden in basic mode.

What's in **v6.1.7** (2026-12-21):
- **Windows:** default WebView2 installer (small, needs WebView2 Runtime) + separate Electron compatibility installer (bundles Chromium). Both share the React UI and self-contained .NET 10 Host. No account, no telemetry, no background service (leave it in the tray for automation/hotkeys).
- **Scoop:** `scoop bucket add ssc-studio https://github.com/SSC-STUDIO/scoop-bucket && scoop install ssc-studio/universaldevicetoolkit` (winget PR is in review: `microsoft/winget-pkgs#513168`).
- **Linux (experimental):** unsigned x64 `AppImage` and `.deb` builds are attached to v6.1.7 alongside the portable Host and `udt` diagnostics CLI (ACPI `platform_profile` fallback, battery conservation, keyboard backlight, telemetry; see `Docs/LINUX.md`).
- **Unsigned builds:** please check the attached `SHA256.txt` / `Experimental_SHA256.txt` before running. macOS support is paused.

- Source & screenshots: https://github.com/SSC-STUDIO/UniversalDeviceToolkit
- Download v6.1.7: https://github.com/SSC-STUDIO/UniversalDeviceToolkit/releases/tag/v6.1.7

If you try it, replies with your full model name, OS build and which control works or doesn't help a lot (please skip serial numbers; on Linux, `udt doctor` output is super helpful).

## Release blurb

Universal Device Toolkit v6.1.7 ships non-blocking dashboard loading, smoother Edit Dashboard toggling, Linux refresh-interval casing parity, Host vendor-complement backoff, experimental Linux x64 AppImage/DEB builds, and a live Scoop bucket (`SSC-STUDIO/scoop-bucket`). Official packages are unsigned; verify downloads with the attached SHA256 manifests.

## Posting notes

Check each community's current self-promotion rules and existing submissions before posting. Use the maintainer disclosure, real screenshots and model-specific evidence. Do not reuse fictional ownership stories, third-party endorsements or unmeasured performance numbers.
