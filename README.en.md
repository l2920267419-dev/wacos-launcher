<div align="center">
  <img src="assets/wacos-256.png" width="112" alt="WacOS Launcher">
  <h1>WacOS Launcher</h1>
  <p><strong>Unofficial WacOS derivative GUI shell: visual interface + complete build-52 package</strong><br>Single file · No admin rights · English / 中文 · Light / dark themes · GUI shell</p>
  <p>
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases/latest"><img src="https://img.shields.io/github/v/release/l2920267419-dev/wacos-launcher?style=flat-square&amp;label=release" alt="Release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/github/license/l2920267419-dev/wacos-launcher?style=flat-square" alt="License"></a>
    <img src="https://img.shields.io/badge/platform-Windows%2011-2f6fed?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET%20Framework-4.x-512bd4?style=flat-square" alt=".NET Framework">
  </p>
  <p>
    <a href="#what-this-is">What this is</a> ·
    <a href="#download">Download</a> ·
    <a href="#interface">Interface</a> ·
    <a href="#features">Features</a> ·
    <a href="#quick-start">Quick start</a> ·
    <a href="#cli">CLI</a> ·
    <a href="#build-from-source">Build</a> ·
    <a href="README.md">中文</a>
  </p>
</div>

> [!IMPORTANT]
> This is an **unofficial WacOS derivative / fan project**. It uses renzyxx's WacOS core and Apple kernel/components, then adds a visual graphical interface — a **GUI shell** layered over WacOS. The launcher code is MIT-licensed; WacOS itself, Apple components and third-party assets remain under their own terms. The complete build-52 package is published separately under upstream written permission in [`wacos-build-52`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52), and is not an MIT project. The source repository contains only the launcher; the complete package includes WacOS and third-party resources.

<p align="center">
  <img src="docs/screenshots/public-en.png" width="720" alt="WacOS Launcher unofficial GUI shell, dark English UI">
</p>

## What this is

**WacOS Launcher is an unofficial WacOS derivative.** It wraps the kernel- and command-line-oriented parts of WacOS in a visual graphical interface — a **GUI shell**. The WacOS build-52 core still does the real work; this project adds launch, stop, restart, status, logs and theming on top.

- **Upstream core**: [renzyxx/WacOS](https://github.com/renzyxx/WacOS) build-52, `WacOSShell` and Apple kernel/components.
- **Added here**: graphical interface, launcher, process status, bilingual logs, light/dark themes, single-instance behavior and a CLI.
- **No kernel replacement**: the project does not rewrite the WacOS core or modify `WacOSShell`; it only provides a GUI and orchestration layer.
- **Two release forms**: `WacOS-build-52.zip` bundles WacOS plus the launcher with the official logo; the `v1.4.10` single-file launcher is for machines that already have WacOS. The current source and release assets are both the `v1.4.10` portability update.

## Compatibility

- **Launcher**: Windows 10/11 x64; uses the built-in .NET Framework 4.x, no extra runtime and no administrator rights. Windows 7/8.1 is untested.
- **WacOS core**: limited upstream, requires Windows 11 22H2 (build 22621) or newer on x64.
- **Not supported / not verified**: 32-bit Windows, Windows on ARM, Windows Server, macOS and Linux. WacOS is a Windows shell project and cannot run natively on macOS/Linux; those platforms would need a separate port.
- **Install discovery**: the launcher checks `WACOS_HOME`, the uninstall registry `InstallLocation`, `%LOCALAPPDATA%\Programs\WacOS`, and the launcher's own/parent folders. No hard-coded drive letter; the launcher can be placed in the WacOS root or elsewhere.

## Download

### Complete WacOS derivative package (recommended)

The complete package (WacOS build-52 plus the launcher carrying the official logo) is published as a single archive, with no separate installer or launcher downloads.

| File | Size | Contents |
|---|---|---|
| [`WacOS-build-52.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/wacos-build-52/WacOS-build-52.zip) | 179.3 MB | Root folder `WacOS`, 1,219 files; includes `WacOSShell`, `WacOSSetup`, the launcher, fonts, sounds, icons, cursors, utility scripts and `README-FIRST.txt` |

The complete package is governed by the upstream WacOS terms, Apple component terms and third-party asset terms, **not by this repository's MIT license**. SHA-256: `7FA19E46A2149E2145C1EB3B3D882A321D7CD52489C99A940954CEAA874702C1`. See the [`wacos-build-52` release](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52).

### Launcher only (WacOS already installed)

The launcher itself is a single-file GUI shell. If WacOS is already installed, download only the launcher:

| Format | File | Contents |
|---|---|---|
| Portable EXE | [`WacOSLauncher-v1.4.10.exe`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10.exe) | Single file, run directly |
| Portable ZIP | [`WacOSLauncher-v1.4.10-portable.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-portable.zip) | EXE + Chinese guide + LICENSE |
| Source ZIP | [`WacOSLauncher-v1.4.10-source.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-source.zip) | Full source, build script, icon, docs and screenshots |
| Checksums | [`SHA256SUMS.txt`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/SHA256SUMS.txt) | SHA-256 for all three launcher assets above |

See the [latest launcher release](https://github.com/l2920267419-dev/wacos-launcher/releases/latest) for launcher assets.

> Requirements: **Launcher** supports Windows 10/11 x64 with the built-in .NET Framework 4.x and needs no extra runtime; **WacOS core** requires Windows 11 22H2 (build 22621) or newer on x64. The launcher is unsigned; SmartScreen may appear on first run.

## Interface

| Dark / Chinese | Light / Chinese | Dark / English |
|:--:|:--:|:--:|
| <img src="docs/screenshots/public-dark.png" width="230" alt="GUI shell dark Chinese"> | <img src="docs/screenshots/public-light.png" width="230" alt="GUI shell light Chinese"> | <img src="docs/screenshots/public-en.png" width="230" alt="GUI shell dark English"> |

## Features

- **Visual GUI shell**: a graphical layer for WacOS start, stop, restart and status queries in one window.
- **Start, stop and restart** WacOS with live process count, build version and state.
- **Reliable stop**: waits 15 seconds for a graceful quit; if WacOSShell is still present, it force-closes the remaining processes instead of leaving the "WacOS did not quit in time" dialog.
- **Crash guard**: restarts WacOS after an unexpected exit, up to 3 times in 10 minutes; can be disabled.
- **Bilingual logs**: existing and new log lines switch between Chinese and English while preserving PID, exit code, duration, version and paths.
- **Two themes**: warm paper white and near black, saved across launches; state is conveyed by text and shape, not color alone.
- **Single instance**: a second launch wakes the existing window instead of creating a duplicate.
- **Zero setup**: one EXE, no registry writes, no admin rights, no PowerShell script dependency.
- **CLI**: `--start`, `--stop`, `--restart`, `--status`, with optional `--out`.
- **Accessible custom controls**: AccessibleRole/Name, tab order, Space/Enter activation and focus cues are kept.

## Quick start

### Option A: complete package (recommended)

1. Download `WacOS-build-52.zip`.
2. Extract it anywhere, preferably outside the system drive.
3. Run `WacOSSetup.exe` in the root folder and follow the installer.
4. After the installer finishes, run `WacOS启动器.exe` from the root folder.

### Option B: WacOS already installed, launcher only

1. Download `WacOSLauncher-v1.4.10.exe`, or extract `WacOSLauncher-v1.4.10-portable.zip`; you can also build `v1.4.10` from source.
2. Place `WacOSLauncher.exe` in the WacOS root, in `%LOCALAPPDATA%\Programs\WacOS`, or anywhere else; it locates `WacOSShell` through the registry, `WACOS_HOME` or relative folders.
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

Requires Windows 10/11 x64, PowerShell 5.1+ or PowerShell 7, and the built-in .NET Framework 4.x `csc.exe`. No NuGet packages or Visual Studio required.

```powershell
pwsh -NoProfile -File .\build.ps1
```

Output: `bin\WacOSLauncher.exe`. `build.ps1` prefers `Framework64` and falls back to `Framework`, so a 32-bit build host also works. The script is UTF-8 with BOM and parses in both Windows PowerShell 5.1 and pwsh 7.

## Project structure

```text
src/
├─ Program.cs            entry, single instance, CLI
├─ AssemblyInfo.cs       version metadata
├─ Core/
│  ├─ Env.cs             paths, environment, version
│  ├─ Config.cs          config load/save
│  ├─ Log.cs             log writer and events
│  ├─ ShellInfo.cs       WacOS state model
│  └─ ShellManager.cs    process scan, start, exit, recovery
└─ UI/
   ├─ LauncherForm.cs    window, theme, language, actions, guard
   ├─ Strings.cs         Chinese/English strings
   ├─ LogText.cs         bilingual historical log replay
   ├─ Theme.cs           light/dark palette
   └─ Controls/          custom buttons, brand block, status card, switch, log view
assets/wacos.ico         multi-size W icon
docs/                    verification notes and screenshots
app.manifest
build.ps1
```

## Design notes

- 40px outer margin, sections 01 / 02 / 03, a 640×164 rounded control card; window 726×749.
- Dark log view: near-black background, off-white text; light log view: warm-white background, dark text; timestamps muted.
- `LogText` compiles log templates into Chinese→English and English→Chinese regexes; switching language repaints existing lines without rewriting the log file.
- Status refresh runs on a background thread with a 6-second cache and lightweight process enumeration; no disk polling while idle.
- Rounded paths for cards and logs are cached by size; timers, log events and tooltips are released when the window closes.

## Verification

v1.4.9 has been checked with a clean-directory build, single-instance launch, `--status`, theme switching, language switching, historical log replay, graceful stop and stuck-process force-stop; the complete package was verified at archive, file and embedded-launcher-hash level. v1.4.10 adds install-path discovery and 32/64-bit build-host compatibility, and has been built and checked with `--status` on Windows 11 x64. See [docs/verification.md](docs/verification.md).

## Contributing

Issues and pull requests are welcome. Please run `build.ps1` before submitting and include your test environment and reproduction steps. For WacOS core or Apple component issues, please report them upstream first; this project only maintains the GUI shell and launcher code.

## License

Code and original repository assets are released under the [MIT License](LICENSE). The WacOS name, the WacOS core, Apple kernel/components, the official logo, the complete WacOS package and third-party assets belong to their respective owners; the `wacos-build-52` release is published under the upstream WacOS terms, Apple component terms and third-party authorizations, not under this repository's MIT license.

---

<p align="center"><a href="README.md">中文 README</a></p>
