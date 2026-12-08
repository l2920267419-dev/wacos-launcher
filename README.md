<div align="center">
  <img src="assets/wacos-256.png" width="112" alt="WacOS Launcher">
  <h1>WacOS Launcher</h1>
  <p><strong>WacOS 二创 GUI 套壳：可视化图形界面 + build-52 完整稳定包</strong><br>单文件 · 免管理员权限 · 中英双语 · 深浅主题 · 二创套壳</p>
  <p>
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases/latest"><img src="https://img.shields.io/github/v/release/l2920267419-dev/wacos-launcher?style=flat-square&amp;label=release" alt="Release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/github/license/l2920267419-dev/wacos-launcher?style=flat-square" alt="License"></a>
    <img src="https://img.shields.io/badge/platform-Windows%2011-2f6fed?style=flat-square" alt="Platform">
    <img src="https://img.shields.io/badge/.NET%20Framework-4.x-512bd4?style=flat-square" alt=".NET Framework">
    <a href="https://github.com/l2920267419-dev/wacos-launcher/releases"><img src="https://img.shields.io/github/downloads/l2920267419-dev/wacos-launcher/total?style=flat-square" alt="Downloads"></a>
  </p>
  <p>
    <a href="#项目定位">项目定位</a> ·
    <a href="#下载">下载</a> ·
    <a href="#界面">界面</a> ·
    <a href="#功能">功能</a> ·
    <a href="#快速开始">快速开始</a> ·
    <a href="#命令行">命令行</a> ·
    <a href="#从源码编译">编译</a> ·
    <a href="README.en.md">English</a>
  </p>
</div>

> [!IMPORTANT]
> 这是**非官方二创 / 衍生项目**。项目使用 renzyxx 的 WacOS 内核及 Apple 内核/组件，在此之上新增可视化图形界面，属于 **GUI 套壳**。启动器代码采用 MIT；WacOS 本体、Apple 组件及第三方素材遵循各自许可。完整 build-52 包按上游书面许可单独发布在 [`wacos-build-52`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52)，不是 MIT 项目。仓库源码只包含启动器；完整包内包含 WacOS 及第三方资源。

<p align="center">
  <img src="docs/screenshots/public-dark.png" width="720" alt="WacOS Launcher 二创 GUI 套壳 深色中文界面">
</p>

## 项目定位

**WacOS Launcher 是 WacOS 的非官方二创 / 衍生项目。** 它把原本偏内核、命令行的 WacOS 操作，包装成可视化图形界面，也就是一个 **GUI 套壳**：内核仍由 WacOS build-52 提供，本项目负责启动、停止、重启、状态展示、日志和主题。

- **上游内核**：[renzyxx/WacOS](https://github.com/renzyxx/WacOS) build-52、`WacOSShell` 及 Apple 内核/组件。
- **本项目新增**：可视化界面、启动器、进程状态、双语日志、深浅主题、单实例和命令行。
- **不替代内核**：项目不重写 WacOS 内核，也不修改 `WacOSShell`；只在外层提供图形化操作与调度。
- **发布形态**：完整包 `WacOS-build-52.zip` 内含 WacOS 与含官方 logo 的启动器；`v1.4.10` 单文件启动器供已经安装 WacOS 的环境单独使用。当前源码与 Release 资产均为 `v1.4.10` 兼容性更新。

## 兼容范围

- **启动器**：Windows 10/11 x64；使用系统自带的 .NET Framework 4.x，不需要额外运行时，不需要管理员权限。Windows 7/8.1 未验证。
- **WacOS 本体**：受上游限制，需要 Windows 11 22H2（build 22621）或更高版本的 x64 系统。
- **不支持 / 未验证**：32 位 Windows、Windows on ARM、Windows Server、macOS、Linux。WacOS 是 Windows Shell 项目，不能直接在 macOS/Linux 上运行；这些平台需要单独移植，不能靠启动器解决。
- **安装路径**：启动器会依次查找 `WACOS_HOME`、卸载注册表 `InstallLocation`、`%LOCALAPPDATA%\Programs\WacOS` 和启动器所在目录/上级目录，不再写死某台电脑的盘符。把启动器放在 WacOS 根目录或任意位置均可识别。

## 下载

### 完整 WacOS 二创包（推荐）

完整包（WacOS build-52 + 含官方 logo 的启动器）以单一压缩包发布，不再拆分安装器、启动器单独下载。

| 文件 | 大小 | 内容 |
|---|---|---|
| [`WacOS-build-52.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/wacos-build-52/WacOS-build-52.zip) | 179.3 MB | 根目录 `WacOS`，1,219 个文件；含 `WacOSShell`、`WacOSSetup`、启动器、字体、音效、图标、光标、工具脚本和 `README-FIRST.txt` |

完整包遵循 WacOS 上游许可、Apple 组件条款及第三方素材条款，**不适用本仓库的 MIT License**。SHA-256：`7FA19E46A2149E2145C1EB3B3D882A321D7CD52489C99A940954CEAA874702C1`。发布页见 [`wacos-build-52`](https://github.com/l2920267419-dev/wacos-launcher/releases/tag/wacos-build-52)。

### 仅启动器（已有 WacOS）

启动器本身是单文件 GUI 套壳；已经安装 WacOS 的用户可以只下载启动器：

| 形式 | 文件 | 内容 |
|---|---|---|
| 单文件 | [`WacOSLauncher-v1.4.10.exe`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10.exe) | 绿色版，下载后直接运行 |
| 便携包 | [`WacOSLauncher-v1.4.10-portable.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-portable.zip) | EXE + 中文说明 + LICENSE |
| 源码包 | [`WacOSLauncher-v1.4.10-source.zip`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/WacOSLauncher-v1.4.10-source.zip) | 完整源码、构建脚本、图标、文档与截图 |
| 校验 | [`SHA256SUMS.txt`](https://github.com/l2920267419-dev/wacos-launcher/releases/download/v1.4.10/SHA256SUMS.txt) | 上述三个启动器资产的 SHA-256 |

前往 [启动器最新 Release](https://github.com/l2920267419-dev/wacos-launcher/releases/latest) 获取启动器资产。

> 系统要求：**启动器**支持 Windows 10/11 x64，基于系统自带的 .NET Framework 4.x，不需要额外运行时；**WacOS 本体**需要 Windows 11 22H2（build 22621）及以上 x64。程序未签名，首次运行可能触发 SmartScreen，可选择“更多信息 → 仍要运行”。

## 界面

| 深色 / 中文 | 浅色 / 中文 | 深色 / English |
|:--:|:--:|:--:|
| <img src="docs/screenshots/public-dark.png" width="230" alt="二创套壳 深色中文"> | <img src="docs/screenshots/public-light.png" width="230" alt="二创套壳 浅色中文"> | <img src="docs/screenshots/public-en.png" width="230" alt="二创套壳 深色英文"> |

## 功能

- **可视化套壳**：在外层提供图形界面，把 WacOS 的启动、停止、重启和状态查询集中到一个窗口。
- **一键控制**：启动、停止、重启 WacOS，并实时显示主进程数量、版本与运行状态。
- **可靠停止**：正常退出等待 15 秒；超时且仍有 WacOSShell 时自动强制结束，不再卡在“没有按时退出”的提示框。
- **崩溃守护**：WacOS 意外退出后自动拉起；10 分钟内最多 3 次，可在界面中关闭。
- **双语日志**：界面与历史日志一起中英切换，PID、退出码、时长、版本号和路径等参数保持不变。
- **双主题**：暖纸白 / 近黑，配置自动保存；状态用文字、形状和明暗表达，不依赖颜色。
- **单实例**：再次启动会唤醒已有窗口，不产生重复进程；关闭启动器不会关闭 WacOS。
- **零依赖部署**：单文件 EXE，不写注册表、不需要管理员权限、不依赖 PowerShell 脚本。
- **命令行**：`--start`、`--stop`、`--restart`、`--status`，方便脚本和快捷方式调用。
- **无障碍与键盘操作**：自绘控件保留 `AccessibleRole` / `AccessibleName`、Tab 顺序、空格/回车激活与焦点框。

## 快速开始

### 方式 A：完整包（推荐）

1. 下载 `WacOS-build-52.zip`。
2. 解压到任意目录，建议放在非系统盘。
3. 运行根目录的 `WacOSSetup.exe`，按向导安装、修复或更新 WacOS。
4. 安装向导结束后，双击根目录的 `WacOS启动器.exe` 即可启动。

### 方式 B：已有 WacOS，仅安装启动器

1. 下载 `WacOSLauncher-v1.4.10.exe`，或解压 `WacOSLauncher-v1.4.10-portable.zip`；也可以从源码构建 `v1.4.10`。
2. 把 `WacOSLauncher.exe` 放到 WacOS 解压目录根部、安装后的 `%LOCALAPPDATA%\Programs\WacOS`，或任意位置；启动器会通过注册表 / `WACOS_HOME` / 相对目录定位 WacOSShell。
3. 双击运行。关闭窗口只关闭启动器，WacOS 继续运行。

配置与日志：

```text
%LOCALAPPDATA%\WacOSLauncher\config.ini
%LOCALAPPDATA%\WacOSLauncher\launcher.log
```

## 命令行

```text
WacOSLauncher.exe --start
WacOSLauncher.exe --stop
WacOSLauncher.exe --restart
WacOSLauncher.exe --status
WacOSLauncher.exe --status --out result.txt
```

退出码：`0` 成功 / 运行中，`2` 未安装或找不到 WacOS，`3` 未运行或停止失败，`4` 启动失败，`5` 参数错误。

## 从源码编译

要求 Windows 10/11 x64、PowerShell 5.1+ 或 PowerShell 7，以及系统自带的 .NET Framework 4.x `csc.exe`。不下载 NuGet 包，不依赖 Visual Studio。

```powershell
pwsh -NoProfile -File .\build.ps1
```

输出：`bin\WacOSLauncher.exe`。`build.ps1` 会优先使用 `Framework64`，没有时回退到 `Framework`，因此不要求构建机一定是 64 位；源码为 UTF-8，已带 BOM，Windows PowerShell 5.1 与 pwsh 7 均可解析。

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
assets/wacos.ico         多尺寸 W 图标
docs/                    验证记录与截图
app.manifest
build.ps1
```

## 设计要点

- 40px 外边距、01 / 02 / 03 分节，控制区为 640×164 圆角卡；窗口 726×749。
- 深色日志为近黑底米白字，浅色日志为暖白底深色字；时间戳灰显。
- `LogText` 把日志模板编译成中→英、英→中两组正则；切换语言时重绘已有日志，不重写日志文件。
- 状态刷新在后台线程完成，使用 6 秒缓存与轻量进程枚举；空闲时不轮询磁盘。
- 自绘卡片和日志的圆角路径按尺寸缓存；关闭窗口时释放定时器、日志事件和 ToolTip。

## 验证

v1.4.9 已完成干净目录构建、单实例、`--status`、主题切换、中英文切换、历史日志双语回放、正常退出与卡死强制结束回归；完整包已完成打包与归档内容校验，内嵌启动器 SHA-256 与发布资产一致。v1.4.10 增加安装路径自动发现和 32/64 位构建兼容，已在 Windows 11 x64 上完成构建与 `--status` 定位测试。详见 [docs/verification.md](docs/verification.md)。

## 参与

欢迎提交 Issue 和 Pull Request。提交前请先运行 `build.ps1`，并在说明中注明测试环境与复现步骤。涉及 WacOS 内核或 Apple 组件的问题，请优先向对应上游反馈；本项目只维护 GUI 套壳和启动器代码。

## 许可证

代码与仓库内自有素材使用 [MIT License](LICENSE)。WacOS 名称、WacOS 内核、Apple 内核/组件、官方 logo、WacOS 完整包及第三方素材的权利归其各自所有者；`wacos-build-52` Release 按 WacOS 上游许可、Apple 组件条款以及第三方素材授权单独发布，不适用本仓库的 MIT License。

---

<p align="center"><a href="README.en.md">English README</a></p>
