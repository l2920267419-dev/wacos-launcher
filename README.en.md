<div align="center">
  <img src="assets/wacos-256.png" width="112" alt="WacOS Launcher">
  <h1>WacOS Launcher</h1>
  <p><strong>Unofficial WacOS GUI-shell derivative</strong><br>Single file · No admin rights · Windows 10/11 x64 · English / 中文 · Light / dark themes</p>
  <p>
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases/latest"><img src="https://img.shields.io/github/v/release/l2920267419-dev/wacos-launcher?style=flat-square&amp;label=release" alt="Release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/github/license/l2920267419-dev/wacos-launcher?style=flat-square" alt="License"></a>
    <img src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-2f6fed?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET%20Framework-4.x-512bd4?style=flat-square" alt=".NET Framework">
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases"><img src="https://img.shields.io/github/downloads/l2920267419-dev/wacos-launcher/total?style=flat-square" alt="Downloads"></a>
  </p>
  <p>
    <a href="#at-a-glance">At a glance</a> ·
    <a href="#download">Download</a> ·
    <a href="#compatibility">Compatibility</a> ·
    <a href="#interface">Interface</a> ·
    <a href="#features">Features</a> ·
    <a href="#quick-start">Quick start</a> ·
    <a href="#cli">CLI</a> ·
    <a href="#build-from-source">Build</a> ·
    <a href="README.md">中文</a>
  </p>
</div>

> [!IMPORTANT]
> This is an **unofficial WacOS derivative / fan project**, not an Apple or WacOS official product. It uses renzyxreal's WacOS and Apple kernel/components, then adds a visual graphical interface — a **GUI shell**. The launcher is MIT-licensed; WacOS itself, Apple components and third-party assets remain under their own terms. The source repository contains only the launcher; the complete package is published separately and is **not** covered by this repository's MIT license.
>
> Upstream baseline: [renzyxreal/WacOS](https://github.com/renzyxreal/WacOS) build-52; the current complete package has been updated to build-63.

<p align="center">
  <img src="docs/screenshots/public-en.png" width="760" alt="WacOS Launcher dark English UI">
</p>

## At a glance

**WacOS Launcher turns the kernel- and command-line-oriented parts of WacOS into a clickable Windows desktop app.** It does not rewrite the WacOS core or modify `WacOSShell`; it only provides start, stop, restart, status, logging and theming on top.

| Your situation | Recommended download |
|---|---|
| WacOS is already installed | **v1.4.10 single-file launcher**; place it anywhere |
| First time with WacOS | **build-63 complete package** with WacOS, launcher and runtime assets |
| Want to build or modify it | **v1.4.10 source package**, launcher source only |

Current versions:

- **Launcher: v1.4.10 / 1.4.10.0** with custom-install discovery and 32/64-bit build-host compatibility.
- **Complete package: build-63**, with boot-hang fixes and smoothness improvements. The upstream archive still bundles v1.4.9; this repository also provides a portable complete package with the v1.4.10 launcher.
- **Platform: launcher Windows 10/11 x64; WacOS core Windows 11 22H2 x64.**

## Download

### Launcher only (WacOS already installed)

For users who already have WacOS and only want to update the GUI shell.

| Format | File | Size | Contents |
|---|---|---:|---|
| Portable EXE | [`WacOSLauncher-v1.4.10.exe`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10.exe) | 88 KB | Single file, run directly |
| Portable ZIP | [`WacOSLauncher-v1.4.10-portable.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-portable.zip) | 50 KB | EXE + Chinese guide + LICENSE |
| Source ZIP | [`WacOSLauncher-v1.4.10-source.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-source.zip) | 170 KB | Full source, build script, icon, docs and screenshots |
| Patch | [`WacOSLauncher-v1.4.10-GitHub.patch`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-GitHub.patch) | 51 KB | Complete patch against v1.4.9 |
| Release bundle | [`WacOSLauncher-v1.4.10-all.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-all.zip) | 281 KB | All files above in one archive |
| Checksums | [`SHA256SUMS.txt`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/SHA256SUMS.txt) | 1 KB | SHA-256 for all release assets |

> The v1.4.10 launcher does not need to live in the WacOS root. It checks `WACOS_HOME`, the uninstall registry `InstallLocation`, the launcher's own/parent folders, and `%LOCALAPPDATA%\Programs\WacOS`.

### Complete WacOS package (fresh install)

For first-time WacOS users. The upstream archive contains WacOS, `WacOSSetup`, the official-logo launcher, fonts, sounds, icons, cursors and utility scripts; this repository's portable complete package is the build-63 runtime plus the v1.4.10 launcher, keeping sounds, icons, cursors and tools, ready to run after extraction.

| File | Size | Core version | Contents |
|---|---:|---|---|
| [`WacOS-build-63-v1.4.10-full.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOS-build-63-v1.4.10-full.zip) | 83.3 MiB | **build-63 + v1.4.10** | 1,249 files; complete runtime + v1.4.10 launcher; portable start script; extract to `D:\WacOS` |
| [`WacOS-build-52.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/wacos-build-63/WacOS-build-52.zip) | 185.3 MiB | **build-63** | 1,285 entries; root `WacOS`; bundled v1.4.9 launcher |

> The archive name still says `WacOS-build-52.zip` for historical reasons; it actually contains **build-63** (see `WacOS/bin/versao.txt`). SHA-256: `f1e1b69fdccadbe79f0cec105787a430c477a48b48f4c295daa93b02429d03e8`. Release: [`wacos-build-63`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-63).

> Portable complete package `WacOS-build-63-v1.4.10-full.zip` SHA-256: `0609b12a288cbf5b3d5c9ca22b72c97d50e392b3f0ada29168dcf837e82142af`. It is built from the current working build-63 runtime and bundles the v1.4.10 launcher; after extraction run `Start-WacOS.cmd` or `WacOSLauncher.exe`.

The complete package follows the upstream WacOS terms, Apple component terms and third-party asset terms; it is **not** covered by this repository's MIT license. The launcher code is MIT-licensed separately.

### Verify downloads

Windows PowerShell:

```powershell
Get-FileHash .\WacOSLauncher-v1.4.10.exe -Algorithm SHA256
Get-FileHash .\WacOS-build-63-v1.4.10-full.zip -Algorithm SHA256
Get-FileHash .\WacOS-build-52.zip -Algorithm SHA256
```

The portable complete package SHA-256 should be `0609b12a288cbf5b3d5c9ca22b72c97d50e392b3f0ada29168dcf837e82142af`; the upstream `WacOS-build-52.zip` should be `f1e1b69fdccadbe79f0cec105787a430c477a48b48f4c295daa93b02429d03e8`. Launcher hashes are listed in `SHA256SUMS.txt`.

## Compatibility

| Component | Supported | Notes |
|---|---|---|
| WacOS Launcher | Windows 10/11 x64 | Single file, no admin rights, built-in .NET Framework 4.x |
| WacOS core | Windows 11 22H2 (build 22621) or newer, x64 | Limited by the upstream core and components |
| Not supported / not verified | 32-bit Windows, Windows on ARM, Windows Server, macOS, Linux | WacOS is a Windows shell project; the launcher cannot make it cross-platform |

**The launcher and the WacOS core are separate.** The launcher can run on Windows 10 x64, but without WacOS it only reports “not installed”; the WacOS core still requires Windows 11 22H2 x64. Windows 7/8.1 is untested.

The launcher is unsigned, so SmartScreen may appear on first run. If the file came from this repository's Release, choose “More info → Run anyway”.

## Interface

| Dark / Chinese | Light / Chinese | Dark / English |
|:--:|:--:|:--:|
| <img src="docs/screenshots/public-dark.png" width="230" alt="Dark Chinese UI"> | <img src="docs/screenshots/public-light.png" width="230" alt="Light Chinese UI"> | <img src="docs/screenshots/public-en.png" width="230" alt="Dark English UI"> |

## Features

- **Visual GUI shell**: start, stop, restart and inspect WacOS from one window.
- **Live status**: process count, build version and running state.
- **Reliable stop**: waits 15 seconds for a graceful quit, then force-closes remaining `WacOSShell` processes.
- **Crash guard**: restarts WacOS after an unexpected exit, up to 3 times in 10 minutes; can be disabled.
- **Bilingual logs**: existing and new lines switch between Chinese and English while preserving PID, exit code, duration, version and paths.
- **Two themes**: warm paper white and near black, saved across launches; state is conveyed by text and shape, not color alone.
- **Single instance**: a second launch wakes the existing window instead of creating a duplicate.
- **Zero setup**: one EXE, no registry writes, no admin rights, no PowerShell script dependency.
- **CLI**: `--start`, `--stop`, `--restart`, `--status`, with optional `--out`.
- **Accessible custom controls**: AccessibleRole/Name, tab order, Space/Enter activation and focus cues are kept.

## What's new in v1.4.10

- **Install-path discovery**: no longer hard-coded to `%LOCALAPPDATA%\Programs\WacOS`. The launcher checks `WACOS_HOME`, `WACOS_INSTALL_DIR`, `WACOS_DIR`, the uninstall registry `InstallLocation`, its own/parent folders and the default directory. Moving WacOS to `D:\WacOS` or anywhere else works.
- **Build compatibility**: `build.ps1` finds the .NET Framework 4.x `csc.exe`, preferring `Framework64` and falling back to `Framework`. Source files are UTF-8 with BOM, so both Windows PowerShell 5.1 and pwsh 7 can build.
- **Status fix**: `--status` now reports `installed=1`, `state=running` and the real shell path for custom install directories.
- Full history: [CHANGELOG.md](CHANGELOG.md).

## Quick start

### Option A: WacOS already installed, launcher only

1. Download `WacOSLauncher-v1.4.10.exe`, or extract `WacOSLauncher-v1.4.10-portable.zip`.
2. Place `WacOSLauncher.exe` in the WacOS root, `%LOCALAPPDATA%\Programs\WacOS`, or anywhere else.
3. Double-click it. Closing the launcher does not close WacOS.

If the launcher cannot find WacOS, set the environment variable before launching:

```bat
set WACOS_HOME=D:\WacOS
WacOSLauncher.exe
```

Configuration and log:

```text
%LOCALAPPDATA%\WacOSLauncher\config.ini
%LOCALAPPDATA%\WacOSLauncher\launcher.log
```

### Option B: fresh install with the complete package

1. Download `WacOS-build-63-v1.4.10-full.zip` (recommended; bundles the v1.4.10 launcher), or the upstream `WacOS-build-52.zip` (actually build-63).
2. Extract it, keeping the `WacOS` folder structure; `D:\WacOS` is recommended.
3. Open `WacOS` and run `WacOSLauncher.exe` or `Start-WacOS.cmd`; run `WacOSSetup.exe` only if you need install/repair.
4. If SmartScreen appears, choose "More info → Run anyway".

The upstream archive still bundles the v1.4.9 launcher; the portable complete package already contains v1.4.10.

## CLI

```text
WacOSLauncher.exe --start
WacOSLauncher.exe --stop
WacOSLauncher.exe --restart
WacOSLauncher.exe --status
WacOSLauncher.exe --status --out result.txt
```

| Exit code | Meaning |
|---:|---|
| `0` | Success / running |
| `2` | WacOS not installed or not found |
| `3` | Not running / stop failed |
| `4` | Start failed |
| `5` | Invalid arguments |

## Build from source

Requires Windows 10/11 x64, PowerShell 5.1+ or PowerShell 7, and the built-in .NET Framework 4.x `csc.exe`. No NuGet packages or Visual Studio required.

```powershell
pwsh -NoProfile -File .\build.ps1
```

Output: `bin\WacOSLauncher.exe`. `build.ps1` selects `Framework64` or `Framework`, and the UTF-8 BOM source files parse in both Windows PowerShell 5.1 and pwsh 7.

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
assets/                  icons and artwork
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

- v1.4.10 has been built and checked on Windows 11 x64: clean-directory build, `--status` discovery, `WACOS_HOME` override and invalid-value fallback.
- The GUI opens, reports `Responding=True`, and leaves no residual process after closing.
- The source package rebuilds; the portable package runs after extraction; the GitHub patch applies to a clean v1.4.9 clone and builds.
- v1.4.9 has been checked for single-instance behavior, theme/language switching, historical log replay, graceful stop and stuck-process force-stop.
- Details: [docs/verification.md](docs/verification.md).

## FAQ

### The launcher says WacOS is not installed

Set `WACOS_HOME` to the WacOS root, or place the launcher in the WacOS root. Also check the uninstall registry `InstallLocation`.

### Does closing the launcher stop WacOS?

No. Closing the window only closes the launcher. Use “Exit WacOS” in the UI to stop WacOS.

### Does it run on Windows 10?

The launcher does; the WacOS core still requires Windows 11 22H2 x64. Without WacOS, the launcher reports “not installed”.

### Does it run on macOS or Linux?

Not directly. WacOS is a Windows shell project, and the launcher is WinForms/.NET Framework; those platforms would need separate ports.

### Why is the complete package still named build-52?

The filename is historical; it contains build-63. Check `WacOS/bin/versao.txt` and the release notes.

## Contributing

Issues and pull requests are welcome. Run `build.ps1` before submitting and include your test environment and reproduction steps. For WacOS core or Apple component issues, please report them upstream first; this project only maintains the GUI shell and launcher code.

## License

Code and original repository assets are released under the [MIT License](LICENSE). The WacOS name, the WacOS core, Apple kernel/components, the official logo, the complete WacOS package and third-party assets belong to their respective owners; the `wacos-build-63` release is published under the upstream WacOS terms, Apple component terms and third-party authorizations, not under this repository's MIT license.

---

<p align="center"><a href="README.md">中文 README</a></p>
