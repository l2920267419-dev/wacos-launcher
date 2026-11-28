<div align="center">
  <img src="assets/wacos-256.png" width="112" alt="WacOS Launcher">
  <h1>WacOS Launcher</h1>
  <p><strong>An unofficial lightweight launcher and complete stable package built on the WacOS core</strong><br>Single file · No admin rights · English / 中文 · Light / dark themes · build-52</p>
  <p>
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases/latest"><img src="https://img.shields.io/github/v/release/l2920267419-dev/wacos-launcher?style=flat-square&amp;label=release" alt="Release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/github/license/l2920267419-dev/wacos-launcher?style=flat-square" alt="License"></a>
    <img src="https://img.shields.io/badge/platform-Windows%2011-2f6fed?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET%20Framework-4.x-512bd4?style=flat-square" alt=".NET Framework">
  </p>
  <p>
    <a href="#download">Download</a> ·
    <a href="#features">Features</a> ·
    <a href="#quick-start">Quick start</a> ·
    <a href="#build-from-source">Build</a> ·
    <a href="README.md">中文</a>
  </p>
</div>

> [!IMPORTANT]
> This is an **unofficial** project and is not affiliated with the WacOS author renzyxx or Apple Inc. The launcher invokes and runs on the WacOSShell core; the complete stable package uses renzyxx's WacOS build-52 core and companion programs and is published separately under his written permission in [`wacos-build-52`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52). It is not MIT-licensed. The source repository contains only the launcher, not WacOS source code; WacOS itself and third-party assets in the complete package remain under their own terms. The open-source W-mark launcher build uses the project's own **W mark**; the official-logo launcher ships only in the authorized complete package.

<p align="center">
  <img src="docs/screenshots/public-en.png" width="720" alt="WacOS Launcher dark English UI">
</p>

## Download

Every stable version is available as both **EXE** and **ZIP**:

| Format | File | Contents |
|---|---|---|
| Portable EXE | [`WacOSLauncher-v1.4.8.exe`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.8/WacOSLauncher-v1.4.8.exe) | Single file, run directly |
| Portable ZIP | [`WacOSLauncher-v1.4.8-portable.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.8/WacOSLauncher-v1.4.8-portable.zip) | EXE + Chinese guide + LICENSE |
| Source ZIP | [`WacOSLauncher-v1.4.8-source.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.8/WacOSLauncher-v1.4.8-source.zip) | Full source, build script, icon, docs and screenshots |
| Checksums | [`SHA256SUMS.txt`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.8/SHA256SUMS.txt) | SHA-256 for all three assets above |

See the [latest release](https://github.com/l2920267419-dev/wacos-launcher/releases/latest) for all launcher assets.

### Complete WacOS stable package

The complete package (WacOS build-52 plus the official-logo launcher) is published separately in the [`wacos-build-52` release](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52), in two archive forms: `WacOS-Stable-build-52.zip` (the complete folder) and `WacOS-All-in-One-build-52.zip` (also includes a `Release/` folder with the installer, launcher, checksums and notes). It contains `WacOSShell`, `WacOSSetup`, fonts, sounds, icons and the launcher, and is governed by the upstream WacOS terms and third-party asset terms, **not by this repository's MIT license**.

> Requirements: Windows 11 (required by WacOS itself). The launcher uses the built-in .NET Framework 4.x and needs no extra runtime. It is unsigned; SmartScreen may appear on first run.

## Features

- **Start, stop and restart** WacOS with live process count, build version and state.
- **Crash guard**: restarts WacOS after an unexpected exit, up to 3 times in 10 minutes; can be disabled.
- **Bilingual logs**: existing and new log lines switch between Chinese and English while preserving PID, exit code, duration, version and paths.
- **Two themes**: warm paper white and near black, saved across launches; state is conveyed by text and shape, not color alone.
- **Single instance**: a second launch wakes the existing window instead of creating a duplicate.
- **Zero setup**: one EXE, no registry writes, no admin rights, no PowerShell script dependency.
- **CLI**: `--start`, `--stop`, `--restart`, `--status`, with optional `--out`.
- **Accessible custom controls**: AccessibleRole/Name, tab order, Space/Enter activation and focus cues are kept.

## Quick start

1. Download `WacOSLauncher-v1.4.8.exe`, or extract `WacOSLauncher-v1.4.8-portable.zip`.
2. Place `WacOSLauncher.exe` next to the WacOS folder, or in `%LOCALAPPDATA%\Programs\WacOS`.
3. Double-click it. Closing the launcher does not close WacOS.

Configuration and log:

```text
%LOCALAPPDATA%\WacOSLauncher\config.ini
%LOCALAPPDATA%\WacOSLauncher\launcher.log
```

## CLI

```text
WacOSLauncher.exe --start
WacOSLauncher.exe --stop
WacOSLauncher.exe --restart
WacOSLauncher.exe --status
WacOSLauncher.exe --status --out result.txt
```

Exit codes: `0` success/running, `2` WacOS not installed, `3` not running/stop failed, `4` start failed, `5` invalid arguments.

## Build from source

Requires Windows 11, PowerShell 7 and the built-in .NET Framework 4.x `csc.exe`. No NuGet packages or Visual Studio required.

```powershell
pwsh -NoProfile -File .\build.ps1
```

Output: `bin\WacOSLauncher.exe`. `build.ps1` is UTF-8; Windows PowerShell 5.1 may fail on its BOM-less UTF-8, so use `pwsh`.

## Verification

v1.4.8 has been checked with a clean clone build, single-instance launch, `--status`, theme switching, language switching, historical log replay and auto-restart. See [docs/verification.md](docs/verification.md).

## Contributing

Issues and pull requests are welcome. Please run `build.ps1` before submitting and include your test environment and reproduction steps.

## License

Code and original repository assets are released under the [MIT License](LICENSE). The WacOS name, official logo, the complete WacOS stable package and third-party assets belong to their respective owners; the `wacos-build-52` release is published under the upstream WacOS terms and third-party authorizations, not under this repository's MIT license.

---

<p align="center"><a href="README.md">中文 README</a></p>
