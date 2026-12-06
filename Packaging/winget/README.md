# Winget submission

Maintainer-side manifest set for `SSC-STUDIO.UniversalDeviceToolkit`. The canonical submission target is the upstream [`microsoft/winget-pkgs`](https://github.com/microsoft/winget-pkgs) repository. This folder is a staging copy only; it is never consumed at build time.

Universal Device Toolkit 6.x uses a new winget identity. Pre-6.x `SSC-STUDIO.LenovoLegionToolkit` manifests were removed from the tree and live only in git history; they are not active release templates.

## Current checked-in manifest (v6.1.6)

| File | Manifest type |
|---|---|
| `SSC-STUDIO.UniversalDeviceToolkit.yaml` | version |
| `SSC-STUDIO.UniversalDeviceToolkit.installer.yaml` | installer |
| `SSC-STUDIO.UniversalDeviceToolkit.locale.en-US.yaml` | defaultLocale |

Provenance, verified 2026-12-06 through the GitHub API and the release assets:

- Installer asset: `UniversalDeviceToolkitWebView2Setup-6.1.6.exe`
  - URL: `https://github.com/SSC-STUDIO/UniversalDeviceToolkit/releases/download/v6.1.6/UniversalDeviceToolkitWebView2Setup-6.1.6.exe`
  - Size: `34,835,835` bytes. The browser redirect reports the same `content-length`.
  - SHA256 (`E6140827C4DA490F51DB6E027CB5AF6A8707E905BA8E465AF2EA822B177E4D09`) comes from the attached `UniversalDeviceToolkit_v6.1.6_SHA256.txt`.
  - `WebView2Setup`, `Full_Setup` and `Online_Setup` are byte-identical aliases of the same installer, so they share that hash.
- Package identity: `SSC-STUDIO.UniversalDeviceToolkit`, version `6.1.6`, `en-US` default locale, GPL-3.0, publisher `SSC-STUDIO`.

Installer facts that the manifest relies on (from `Apps/Electron/electron-builder.yml` and `Apps/Electron/buildResources/installer.nsh`):

- Installer type is **`nsis`**: the binary is an electron-builder NSIS installer (`oneClick: false`, `perMachine: true`), confirmed by the `Nullsoft Install System` marker in the packaged setup executable.
- Silent switch is **`/S`** for both `Silent` and `SilentWithProgress`; never use `--silent`, `/SILENT` or `/VERYSILENT`.
- It installs **per machine** to `%ProgramFiles%\Universal Device Toolkit`, so the manifest declares `Scope: machine`.
- The installer UI is multilingual but the default WebView2 package requires the **Microsoft Edge WebView2 Runtime** on the target machine; winget does not install that runtime for you.
- Only the default WebView2 package is submitted. The Electron compatibility installer is a separate, much larger download and is not a winget package in this release.

## Validate locally (Windows)

```powershell
winget validate Packaging\winget
winget install --manifest Packaging\winget
winget uninstall SSC-STUDIO.UniversalDeviceToolkit
```

`winget validate --manifest <path>` also works when a winget build rejects the folder shorthand; the `README.md` in this folder is ignored by the validator. Do not publish until `winget validate` reports zero errors.

## Submit a pull request

1. Fork `microsoft/winget-pkgs` and create a branch such as `ssc-studio-universal-device-toolkit-6.1.6`.
2. Copy the three `SSC-STUDIO.UniversalDeviceToolkit.*.yaml` files from this folder into `manifests/s/SSC-STUDIO/UniversalDeviceToolkit/6.1.6/` in the fork.
3. Validate the copied folder with `winget validate manifests\s\SSC-STUDIO\UniversalDeviceToolkit\6.1.6` and confirm no errors.
4. Commit with the title `New package: SSC-STUDIO.UniversalDeviceToolkit version 6.1.6`, push, and open a PR against `microsoft/winget-pkgs`.
5. Watch the validation bot: it checks the URL, SHA256, installer type and silent install. A rejection is usually a hash or URL mismatch, not a schema error.

## Relationship to `Prepare-PackageManifests.ps1`

`Packaging/Prepare-PackageManifests.ps1` generates a versioned tree at `Packaging/winget/manifests/s/SSC-STUDIO/UniversalDeviceToolkit/<version>/` (the path the release workflow validates) and emits `InstallerType: nsis` with explicit `/S` silent switches; `Packaging/Test-PackageManifests.ps1` asserts the same value, and the checked-in v6.1.6 set above follows that style. The release workflow regenerates and validates the nested tree for each release; this folder is the maintainer staging copy for the upstream winget-pkgs submission.

## Release checklist

1. Publish the stable GitHub release with the WebView2 installer, the Electron compatibility installer, the two WebView2 portable ZIPs, the cross-platform CLI ZIP and `UniversalDeviceToolkit_vX.Y.Z_SHA256.txt`.
2. Collect the final asset URL and the `UniversalDeviceToolkitWebView2Setup-X.Y.Z.exe` hash from that SHA256 manifest. Do not create a version folder or submit a manifest before both are final.
3. Update the three checked-in manifest files (`PackageVersion`, installer URL, `InstallerSha256`, `ReleaseDate`) and add a new `manifests/s/...` folder only when submitting, as described above.
4. Keep the installer URL on the authoritative GitHub Release; never point the manifest at a mirror.
5. 6.x is a package-manager breaking change: the legacy package ID does not upgrade in place. State the new ID in the release notes.

## Notes

- Do not create placeholder version folders under the active manifest tree.
- `winget install` and in-app updates use the same install; the release notes should say so.
- A future compatibility-shell package, if ever wanted, needs its own PackageIdentifier or an `AppsAndFeaturesEntries`/installer distinction; do not mix both installers in one manifest.
