# Release notes template / 发布说明模板

GitHub Release 正文模板，供**下一个稳定版**发布时复制。用户通常只读首屏，所以首屏必须是"下载哪个文件 + 未签名说明 + SHA256 + 升级 3 步"；Highlights/Fixed 放在首屏之后。

- 占位符用 `{{...}}`，发布前全部替换（见文末《填写规范》）。
- 文末的"v6.1.6 参考值"是 2026-11-01 的真实资产数据，可直接对照格式与量级，不要原样发布。
- 先英文、后中文；两个部分都保留在正文里（GitHub Release 不支持双语切换）。
- 本模板只用于稳定版 `vX.Y.Z`；预览版请在 GitHub 上勾选 **Pre-release**，并删掉下载表里的"Upgrade from 6.1.x"段。

---

## English template (copy from the line below)

````markdown
## Universal Device Toolkit v{{VERSION}} — {{RELEASE_DATE}}

{{ONE_LINE_SUMMARY}}

### Which file should I download?

| If you are... | Download | Size | SHA256 |
|---|---|---|---|
| Windows 10/11 x64 user, normal install (recommended) | `UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe` | {{SIZE_MIB}} MiB | `{{SHA256_INSTALLER}}` |
| Already using the Electron compatibility shell | `UniversalDeviceToolkitCompatibilitySetup-{{VERSION}}.exe` | {{SIZE_MIB}} MiB | `{{SHA256_COMPAT}}` |
| Portable, no installer | `UniversalDeviceToolkit_v{{VERSION}}_Full_win-x64.zip` | {{SIZE_MIB}} MiB | `{{SHA256_PORTABLE}}` |
| Diagnostics CLI (Windows/Linux, experimental) | `UniversalDeviceToolkit_v{{VERSION}}_CLI_cross-platform.zip` | {{SIZE_MIB}} MiB | `{{SHA256_CLI}}` |
| Verifying any download | `UniversalDeviceToolkit_v{{VERSION}}_SHA256.txt` | {{SIZE_KB}} KiB | - |

`UniversalDeviceToolkitWebView2Setup-*.exe`, `*_Full_Setup.exe` and `*_Online_Setup.exe` are byte-identical copies of the same installer; pick any one. The default package requires the Microsoft Edge WebView2 Runtime. The compatibility package bundles Chromium and does not need it. Neither package needs a separate .NET Desktop Runtime.

### This build is unsigned - verify SHA256 before running

The Windows packages in this release are **unsigned** (no Authenticode publisher signature), and Azure Trusted Signing is not part of the release. SHA256 proves file integrity, not publisher identity.

```powershell
Get-FileHash .\UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe -Algorithm SHA256
# or: certutil -hashfile UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe SHA256
```

Compare the result with the attached `UniversalDeviceToolkit_v{{VERSION}}_SHA256.txt`. If it does not match, do not install the file.

### Upgrading from 6.1.x in 3 steps

1. Check which shell you have: Settings -> About shows WebView2 or Electron compatibility. In-app updates stay within the installed shell's channel.
2. Download the matching installer for that shell and verify its SHA256 (see above).
3. Exit UDT from the tray, then run the installer. It replaces the existing per-machine install in place and keeps your settings. Portable ZIP users replace the extracted folder and keep `%LOCALAPPDATA%\UniversalDeviceToolkit`.

### Platform status

- **Windows 10/11 x64**: supported product.
- **Linux**: experimental developer surface only (Electron shell source, portable Host, CrossPlatform diagnostics CLI). There is no official Linux Electron release; the CLI ZIP is a diagnostics tool that needs the .NET 10 runtime. See `Docs/LINUX.md`. Do not treat a local `npm run dist:linux` build as a release artifact.
- **macOS**: support is paused. Source is retained for future restoration; no builds, packages, CI or support.

### Highlights

- {{HIGHLIGHT_1}}
- {{HIGHLIGHT_2}}

### Fixed

- {{FIX_1}}
- {{FIX_2}}

### Changed

- {{CHANGE_1}}

### If UDT helps, star the repo

GitHub stars are how the next Legion owner finds a Vantage-free toolkit:
https://github.com/SSC-STUDIO/UniversalDeviceToolkit/stargazers

Compatibility feedback is welcome. Include the full model name, Windows version, UDT version and the control you tried:
https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues
````

## 中文模板（从下一行开始复制）

````markdown
## Universal Device Toolkit v{{VERSION}} — {{RELEASE_DATE}}

{{一句话更新摘要}}

### 应该下载哪个文件？

| 你的情况 | 下载 | 大小 | SHA256 |
|---|---|---|---|
| Windows 10/11 x64 普通安装（推荐） | `UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe` | {{SIZE_MIB}} MiB | `{{SHA256_INSTALLER}}` |
| 已在使用 Electron 兼容壳 | `UniversalDeviceToolkitCompatibilitySetup-{{VERSION}}.exe` | {{SIZE_MIB}} MiB | `{{SHA256_COMPAT}}` |
| 免安装便携版 | `UniversalDeviceToolkit_v{{VERSION}}_Full_win-x64.zip` | {{SIZE_MIB}} MiB | `{{SHA256_PORTABLE}}` |
| 诊断 CLI（Windows/Linux，实验性） | `UniversalDeviceToolkit_v{{VERSION}}_CLI_cross-platform.zip` | {{SIZE_MIB}} MiB | `{{SHA256_CLI}}` |
| 校验下载文件 | `UniversalDeviceToolkit_v{{VERSION}}_SHA256.txt` | {{SIZE_KB}} KiB | - |

`UniversalDeviceToolkitWebView2Setup-*.exe`、`*_Full_Setup.exe` 与 `*_Online_Setup.exe` 是同一个安装包的逐字节副本，任选其一即可。默认包需要系统已安装 Microsoft Edge WebView2 Runtime；Electron 兼容包内嵌 Chromium，不依赖 WebView2。两种包都不需要另装 .NET 桌面运行时。

### 本次为未签名构建，安装前请校验 SHA256

本版本 Windows 安装包**未签名**（没有 Authenticode 发布者签名），发布流程不再包含 Azure Trusted Signing。SHA256 只证明文件完整性，不能代替发布者签名。

```powershell
Get-FileHash .\UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe -Algorithm SHA256
# 或：certutil -hashfile UniversalDeviceToolkitWebView2Setup-{{VERSION}}.exe SHA256
```

把结果与随附的 `UniversalDeviceToolkit_v{{VERSION}}_SHA256.txt` 对比；不一致就不要安装。

### 从 6.1.x 升级的 3 个步骤

1. 确认当前壳：设置 -> 关于 会显示 WebView2 或 Electron 兼容壳；应用内更新只在已安装壳的渠道内进行。
2. 下载对应壳的安装包，并按上面的方法校验 SHA256。
3. 从托盘完全退出 UDT，再运行安装包。它会原地替换现有的按机器安装并保留设置。使用便携 ZIP 的用户替换解压目录，保留 `%LOCALAPPDATA%\UniversalDeviceToolkit` 数据。

### 平台状态

- **Windows 10/11 x64**：正式支持。
- **Linux**：仅实验性开发面（Electron 壳源码、可移植 Host、CrossPlatform 诊断 CLI）。没有官方 Linux Electron 发行包；CLI ZIP 是诊断工具，需要 .NET 10 运行时。详见 `Docs/LINUX.md`。不要把本地 `npm run dist:linux` 构建当作发行产物。
- **macOS**：支持已暂停。源码保留供未来恢复，当前无构建、无安装包、无 CI、无支持承诺。

### 重点更新

- {{亮点_1}}
- {{亮点_2}}

### 修复

- {{修复_1}}
- {{修复_2}}

### 变更

- {{变更_1}}

### 如果 UDT 对你有用，欢迎点个 Star

GitHub 星标是下一位拯救者用户找到 Vantage 替代工具的途径：
https://github.com/SSC-STUDIO/UniversalDeviceToolkit/stargazers

欢迎反馈兼容性：请带上完整机型、Windows 版本、UDT 版本和具体功能：
https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues
````

---

## 填写规范 / Fill-in rules

| 占位符 | 取值来源 |
|---|---|
| `{{VERSION}}` | 发布 tag 去掉 `v`，例如 `6.1.6` |
| `{{RELEASE_DATE}}` | 发布日，`YYYY-MM-DD`，与 release 的 `ReleaseDate` 一致 |
| `{{ONE_LINE_SUMMARY}}` / `{{一句话更新摘要}}` | 一句话，只写用户能感知的变化，不写内部重构 |
| `{{SIZE_MIB}}` / `{{SIZE_KB}}` | 资产字节数换算：MiB = bytes / 1048576，保留 1~2 位小数 |
| `{{SHA256_*}}` | 直接取 `UniversalDeviceToolkit_v{{VERSION}}_SHA256.txt`，保持 64 位大写或小写一致 |
| `{{HIGHLIGHT_*}}` / `{{FIX_*}}` / `{{CHANGE_*}}` | 从 `CHANGELOG.md` 与 release commit 中提炼，各 1~3 条，中文版需对应翻译 |

发布前三项检查：

1. 首屏表格里的文件名、大小、SHA256 与 GitHub 资产逐项一致（大小写、`v` 前缀、连字符）。
2. "未签名"与 SHA256 说明必须保留，除非真的恢复了 Authenticode 签名，否则不要删除或改写。
3. Linux/macOS 两行平台状态必须保留；政策变化时同步更新 `README.md`、`README_zh-hans.md` 与 `Docs/LINUX.md`。

## v6.1.6 参考值（2026-11-01 真实资产，勿原样发布）

| 资产 | 字节数 | 约合 | SHA256 |
|---|---|---|---|
| `UniversalDeviceToolkitWebView2Setup-6.1.6.exe` | 34,835,835 | 33.2 MiB | `e6140827c4da490f51db6e027cb5af6a8707e905ba8e465af2ea822b177e4d09` |
| `UniversalDeviceToolkit_v6.1.6_Full_Setup.exe` / `_Online_Setup.exe` | 34,835,835 | 33.2 MiB | 与 WebView2Setup 相同 |
| `UniversalDeviceToolkitCompatibilitySetup-6.1.6.exe` | 139,024,084 | 132.6 MiB | `33b299e4cbda9e1f683b0ede90754ec6965c10e9588e900ad5c2f5f72a2d635b` |
| `UniversalDeviceToolkit_v6.1.6_Full_win-x64.zip` / `_Online_win-x64.zip` | 48,302,410 | 46.1 MiB | `bdefce12312b9c52611fa20d085b542e28cf25586f2a37958cbbcad50b264bc6` |
| `UniversalDeviceToolkit_v6.1.6_CLI_cross-platform.zip` | 432,448 | 0.4 MiB | `2a6fcced354e677c3998a54756794ea286faf317891565fea7a8369e5143cc57` |
| `UniversalDeviceToolkit_v6.1.6_SHA256.txt` | 807 | 0.8 KiB | - |

来源：`https://github.com/SSC-STUDIO/UniversalDeviceToolkit/releases/tag/v6.1.6` 与随附的 `UniversalDeviceToolkit_v6.1.6_SHA256.txt`（2026-12-06 核对）。
