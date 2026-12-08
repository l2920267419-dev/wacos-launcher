<div align="center">
  <img src="assets/wacos-256.png" width="112" alt="WacOS Launcher">
  <h1>WacOS Launcher</h1>
  <p><strong>WacOS 非官方二创 GUI 套壳</strong><br>单文件 · 免管理员 · Windows 10/11 x64 · 中英双语 · 深浅主题</p>
  <p>
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases/latest"><img src="https://img.shields.io/github/v/release/l2920267419-dev/wacos-launcher?style=flat-square&amp;label=release" alt="Release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/github/license/l2920267419-dev/wacos-launcher?style=flat-square" alt="License"></a>
    <img src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-2f6fed?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET%20Framework-4.x-512bd4?style=flat-square" alt=".NET Framework">
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases"><img src="https://img.shields.io/github/downloads/l2920267419-dev/wacos-launcher/total?style=flat-square" alt="Downloads"></a>
  </p>
  <p>
    <a href="#一分钟了解">一分钟了解</a> ·
    <a href="#下载">下载</a> ·
    <a href="#兼容范围">兼容范围</a> ·
    <a href="#界面">界面</a> ·
    <a href="#功能">功能</a> ·
    <a href="#快速开始">快速开始</a> ·
    <a href="#命令行">命令行</a> ·
    <a href="#从源码编译">编译</a> ·
    <a href="README.en.md">English</a>
  </p>
</div>

> [!IMPORTANT]
> 这是**非官方二创 / 衍生项目**，不是 Apple 或 WacOS 官方产品。项目使用 renzyxreal 的 WacOS 及 Apple 内核/组件，在此之上新增可视化图形界面，属于 **GUI 套壳**。启动器代码采用 MIT；WacOS 本体、Apple 组件及第三方素材遵循各自许可。仓库源码只包含启动器；完整包按上游许可单独发布，**不适用本仓库的 MIT License**。
>
> 上游基线为 [renzyxreal/WacOS](https://github.com/renzyxreal/WacOS) build-52；当前完整包已更新到 build-63。

<p align="center">
  <img src="docs/screenshots/public-dark.png" width="760" alt="WacOS Launcher 深色中文界面">
</p>

## 一分钟了解

**WacOS Launcher 把偏内核、命令行的 WacOS 操作，包装成一个可点击的 Windows 图形界面。** 它不重写 WacOS 内核，也不修改 `WacOSShell`，只负责启动、停止、重启、状态、日志和主题。

| 你的情况 | 建议下载 |
|---|---|
| 已经安装 WacOS | **v1.4.10 单文件启动器**，替换或放在任意目录即可 |
| 第一次接触 WacOS | **build-63 完整包**，内含 WacOS、启动器和运行资源 |
| 想自己编译或二次开发 | **v1.4.10 源码包**，只包含启动器源码 |

当前版本：

- **启动器：v1.4.10 / 1.4.10.0**，新增自定义安装路径发现与 32/64 位构建兼容。
- **完整包：build-63**，修复开机卡死并优化流畅度。上游原包内置 v1.4.9；本仓库另提供整合 v1.4.10 启动器的便携完整包。
- **平台：启动器 Windows 10/11 x64；WacOS 本体 Windows 11 22H2 x64。**

## 下载

### 仅启动器（已有 WacOS）

适合已经安装 WacOS、只想更新外层启动器的用户。

| 形式 | 文件 | 大小 | 内容 |
|---|---|---:|---|
| 单文件 | [`WacOSLauncher-v1.4.10.exe`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10.exe) | 88 KB | 绿色版，下载后直接运行 |
| 便携包 | [`WacOSLauncher-v1.4.10-portable.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-portable.zip) | 50 KB | EXE + 中文说明 + LICENSE |
| 源码包 | [`WacOSLauncher-v1.4.10-source.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-source.zip) | 170 KB | 完整源码、构建脚本、图标、文档与截图 |
| 补丁 | [`WacOSLauncher-v1.4.10-GitHub.patch`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-GitHub.patch) | 51 KB | 相对 v1.4.9 的完整补丁 |
| 发布合集 | [`WacOSLauncher-v1.4.10-all.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-all.zip) | 281 KB | 以上文件打包合集 |
| 校验 | [`SHA256SUMS.txt`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/SHA256SUMS.txt) | 1 KB | 全部发布资产的 SHA-256 |

> v1.4.10 的启动器不要求放在 WacOS 根目录。它会依次查找 `WACOS_HOME`、卸载注册表 `InstallLocation`、启动器所在目录及上级目录、`%LOCALAPPDATA%\Programs\WacOS`。

### 完整 WacOS 包（全新安装）

适合第一次安装 WacOS 的用户。上游原始包包含 WacOS、`WacOSSetup`、官方 logo 启动器、字体、音效、图标、光标和工具脚本；本仓库便携完整包为 build-63 运行目录 + v1.4.10 启动器，保留音效、图标、光标和工具，解压即可运行。

| 文件 | 大小 | 内含版本 | 内容 |
|---|---:|---|---|
| [`WacOS-build-63-v1.4.10-full.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOS-build-63-v1.4.10-full.zip) | 83.3 MiB | **build-63 + v1.4.10** | 1,249 个文件；完整运行目录 + v1.4.10 启动器；便携启动脚本；推荐解压到 `D:\WacOS` |
| [`WacOS-build-52.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/wacos-build-63/WacOS-build-52.zip) | 185.3 MiB | **build-63** | 1,285 个条目；根目录 `WacOS`；内置 v1.4.9 启动器 |

> 文件名沿用 `WacOS-build-52.zip` 是历史原因，实际内含 **build-63**（见 `WacOS/bin/versao.txt`），比旧 build-52 包新。SHA-256：`f1e1b69fdccadbe79f0cec105787a430c477a48b48f4c295daa93b02429d03e8`。发布页：[`wacos-build-63`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-63)。

> 便携完整包 `WacOS-build-63-v1.4.10-full.zip` 的 SHA-256：`0609b12a288cbf5b3d5c9ca22b72c97d50e392b3f0ada29168dcf837e82142af`。它由当前可运行的 build-63 运行目录制作，启动器已替换为 v1.4.10；解压后可直接运行 `Start-WacOS.cmd` 或 `WacOSLauncher.exe`。

完整包遵循 WacOS 上游许可、Apple 组件条款及第三方素材条款，**不适用本仓库的 MIT License**。启动器代码单独以 MIT 发布。

### 校验下载

Windows PowerShell：

```powershell
Get-FileHash .\WacOSLauncher-v1.4.10.exe -Algorithm SHA256
Get-FileHash .\WacOS-build-63-v1.4.10-full.zip -Algorithm SHA256
Get-FileHash .\WacOS-build-52.zip -Algorithm SHA256
```

便携完整包的 SHA-256 应为 `0609b12a288cbf5b3d5c9ca22b72c97d50e392b3f0ada29168dcf837e82142af`；上游 `WacOS-build-52.zip` 应为 `f1e1b69fdccadbe79f0cec105787a430c477a48b48f4c295daa93b02429d03e8`。启动器资产的校验值见 `SHA256SUMS.txt`。

## 兼容范围

| 组件 | 支持范围 | 说明 |
|---|---|---|
| WacOS Launcher | Windows 10/11 x64 | 单文件、免管理员、使用系统自带 .NET Framework 4.x |
| WacOS 本体 | Windows 11 22H2（build 22621）及以上 x64 | 受上游内核和组件限制 |
| 不支持 / 未验证 | 32 位 Windows、Windows on ARM、Windows Server、macOS、Linux | WacOS 是 Windows Shell 项目，不能靠启动器跨平台 |

**启动器和 WacOS 本体要分开看。** 启动器可以在 Windows 10 x64 上运行，但没有 WacOS 本体时只能显示“未安装”；WacOS 本体仍然要求 Windows 11 22H2 x64。Windows 7/8.1 未验证。

程序未签名，首次运行可能触发 SmartScreen。确认文件来自本仓库 Release 后，可选择“更多信息 → 仍要运行”。

## 界面

| 深色 / 中文 | 浅色 / 中文 | 深色 / English |
|:--:|:--:|:--:|
| <img src="docs/screenshots/public-dark.png" width="230" alt="深色中文界面"> | <img src="docs/screenshots/public-light.png" width="230" alt="浅色中文界面"> | <img src="docs/screenshots/public-en.png" width="230" alt="深色英文界面"> |

## 功能

- **可视化套壳**：把 WacOS 的启动、停止、重启和状态查询集中到一个窗口。
- **一键控制**：启动、停止、重启 WacOS，并实时显示主进程数量、版本与运行状态。
- **可靠停止**：正常退出等待 15 秒；超时且仍有 `WacOSShell` 时自动强制结束残留进程。
- **崩溃守护**：WacOS 意外退出后自动拉起；10 分钟内最多 3 次，可在界面中关闭。
- **双语日志**：界面与历史日志一起中英切换，PID、退出码、时长、版本号和路径等参数保持不变。
- **双主题**：暖纸白 / 近黑，配置自动保存；状态用文字、形状和明暗表达，不依赖颜色。
- **单实例**：再次启动会唤醒已有窗口，不产生重复进程；关闭启动器不会关闭 WacOS。
- **零依赖部署**：单文件 EXE，不写注册表、不需要管理员权限、不依赖 PowerShell 脚本。
- **命令行**：`--start`、`--stop`、`--restart`、`--status`，方便脚本和快捷方式调用。
- **无障碍与键盘操作**：自绘控件保留 `AccessibleRole` / `AccessibleName`、Tab 顺序、空格/回车激活与焦点框。

## v1.4.10 更新

- **安装路径自动发现**：不再只认 `%LOCALAPPDATA%\Programs\WacOS`；支持 `WACOS_HOME`、`WACOS_INSTALL_DIR`、`WACOS_DIR`、卸载注册表 `InstallLocation`、启动器相对目录和默认目录。搬家到 `D:\WacOS` 或任意目录也能正确识别。
- **构建兼容**：`build.ps1` 自动查找 `.NET Framework 4.x` 的 `csc.exe`，优先 `Framework64`，缺失时回退 `Framework`；源码改为 UTF-8 BOM，Windows PowerShell 5.1 与 pwsh 7 均可构建。
- **状态判断修复**：自定义安装目录下 `--status` 可正确返回 `installed=1`、`state=running` 和真实 Shell 路径。
- 完整变更见 [CHANGELOG.md](CHANGELOG.md)。

## 快速开始

### 方式 A：已有 WacOS，仅安装启动器

1. 下载 `WacOSLauncher-v1.4.10.exe`，或解压 `WacOSLauncher-v1.4.10-portable.zip`。
2. 把 `WacOSLauncher.exe` 放到 WacOS 根目录、`%LOCALAPPDATA%\Programs\WacOS`，或任意位置。
3. 双击运行。关闭窗口只关闭启动器，WacOS 继续运行。

如果启动器找不到 WacOS，可临时设置环境变量后启动：

```bat
set WACOS_HOME=D:\WacOS
WacOSLauncher.exe
```

配置与日志：

```text
%LOCALAPPDATA%\WacOSLauncher\config.ini
%LOCALAPPDATA%\WacOSLauncher\launcher.log
```

### 方式 B：全新安装完整包

1. 下载 `WacOS-build-63-v1.4.10-full.zip`（推荐，已整合 v1.4.10 启动器），或下载上游原始包 `WacOS-build-52.zip`（实际为 build-63）。
2. 解压到任意目录；便携完整包建议保持 `WacOS` 文件夹结构，放到 `D:\WacOS`。
3. 进入 `WacOS`，运行 `WacOSLauncher.exe` 或 `Start-WacOS.cmd`；需要安装/修复时再运行 `WacOSSetup.exe`。
4. 首次启动若出现 SmartScreen，选择“更多信息 → 仍要运行”。

上游原始包内置 v1.4.9 启动器；便携完整包已替换为 v1.4.10，无需再单独覆盖。

## 命令行

```text
WacOSLauncher.exe --start
WacOSLauncher.exe --stop
WacOSLauncher.exe --restart
WacOSLauncher.exe --status
WacOSLauncher.exe --status --out result.txt
```

| 退出码 | 含义 |
|---:|---|
| `0` | 成功 / 运行中 |
| `2` | 未安装或找不到 WacOS |
| `3` | 未运行或停止失败 |
| `4` | 启动失败 |
| `5` | 参数错误 |

## 从源码编译

要求 Windows 10/11 x64、PowerShell 5.1+ 或 PowerShell 7，以及系统自带的 .NET Framework 4.x `csc.exe`。不下载 NuGet 包，不依赖 Visual Studio。

```powershell
pwsh -NoProfile -File .\build.ps1
```

输出：`bin\WacOSLauncher.exe`。`build.ps1` 会自动选择 `Framework64` 或 `Framework`，源码带 UTF-8 BOM，Windows PowerShell 5.1 与 pwsh 7 均可解析。

## 项目结构

```text
src/
├─ Program.cs            入口、单实例、命令行
├─ AssemblyInfo.cs       版本信息
├─ Core/
│  ├─ Env.cs             路径、环境、版本读取
│  ├─ Config.cs          配置加载与保存
│  ├─ Log.cs             日志写入与事件
│  ├─ ShellInfo.cs       WacOS 状态模型
│  └─ ShellManager.cs    进程扫描、启动、退出、修复
└─ UI/
   ├─ LauncherForm.cs    窗口、主题、语言、操作与守护
   ├─ Strings.cs         中英文文案
   ├─ LogText.cs         日志正文双语回放
   ├─ Theme.cs           黑白配色
   └─ Controls/          自绘按钮、品牌块、状态卡、开关、日志区
assets/                  图标与素材
docs/                    验证记录与截图
app.manifest
build.ps1
```

## 实现要点

- 40px 外边距、01 / 02 / 03 分节，控制区为 640×164 圆角卡；窗口 726×749。
- 深色日志为近黑底米白字，浅色日志为暖白底深色字；时间戳灰显。
- `LogText` 把日志模板编译成中→英、英→中两组正则；切换语言时重绘已有日志，不重写日志文件。
- 状态刷新在后台线程完成，使用 6 秒缓存与轻量进程枚举；空闲时不轮询磁盘。
- 自绘卡片和日志的圆角路径按尺寸缓存；关闭窗口时释放定时器、日志事件和 ToolTip。

## 验证

- v1.4.10 已在 Windows 11 x64 上完成干净目录构建、`--status` 定位、`WACOS_HOME` 覆盖与无效值回退测试。
- 启动器 GUI 可正常打开、`Responding=True`，关闭后无残留进程。
- 源码包可重新构建；便携包解压后可直接运行；GitHub patch 可在 v1.4.9 干净 clone 上应用并构建。
- v1.4.9 已完成单实例、主题切换、中英文切换、历史日志回放、正常退出与卡死强制结束回归。
- 详细记录见 [docs/verification.md](docs/verification.md)。

## 常见问题

### 启动器提示找不到 WacOS

设置 `WACOS_HOME` 指向 WacOS 根目录，或把启动器放到 WacOS 根目录。也可以检查卸载注册表的 `InstallLocation` 是否正确。

### 关闭启动器会退出 WacOS 吗？

不会。关闭窗口只关闭启动器，WacOS 继续运行；需要退出 WacOS 时使用界面中的“退出 WacOS”。

### Windows 10 能用吗？

启动器可以；WacOS 本体仍要求 Windows 11 22H2 x64。Windows 10 上没有 WacOS 本体时，启动器只能显示“未安装”。

### macOS / Linux 能用吗？

不能直接运行。WacOS 是 Windows Shell 项目，启动器也是 WinForms/.NET Framework 程序；这些平台需要单独移植。

### 为什么完整包文件名还是 build-52？

文件名是历史原因，实际内含 build-63。请以 `WacOS/bin/versao.txt` 和 Release 说明为准。

## 参与

欢迎提交 Issue 和 Pull Request。提交前请先运行 `build.ps1`，并在说明中注明测试环境与复现步骤。涉及 WacOS 内核或 Apple 组件的问题，请优先向对应上游反馈；本项目只维护 GUI 套壳和启动器代码。

## 许可证

代码与仓库内自有素材使用 [MIT License](LICENSE)。WacOS 名称、WacOS 内核、Apple 内核/组件、官方 logo、WacOS 完整包及第三方素材的权利归其各自所有者；`wacos-build-63` Release 按 WacOS 上游许可、Apple 组件条款以及第三方素材授权单独发布，不适用本仓库的 MIT License。

---

<p align="center"><a href="README.en.md">English README</a></p>
