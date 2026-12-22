# Assets (single source of truth)

All product brand and marketing media live **here** under the repository root.

| Path | Use |
|---|---|
| `Icon.ico` | Application icon, tray, Electron `buildResources` |
| `Logo.png` | README, site, about UI resource |
| `Default_exe.png` | Fallback process icon in automation UI |
| `Screenshot_*.png` | README screenshots |
| `UDT_Promo_en.mp4` | 30-second English README trailer (`v6.1.7` UI preview, simulated telemetry, EN VO & captions) |
| `UDT_Promo_zh.mp4` | 30-second Chinese README trailer (`v6.1.7` UI preview, simulated telemetry, ZH VO & captions) |
| `UDT_Promo_poster.jpg` | Trailer poster (shared, `v6.1.7` UI preview) |
| `Brand/` | Trace symbol SVGs, tray PNGs, multi-size PNG icons |

The Electron shell consumes these via `Apps/Electron/buildResources` and `resources/`. Do not reintroduce a WPF `AssetResources.resx` copy of brand binaries.
