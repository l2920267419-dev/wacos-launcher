# WacOS Launcher

一个独立、免管理员权限、单文件的 WacOS 桌面环境启动器。放在 WacOS 安装目录或解压目录旁边，双击即可启动；关闭启动器不会关闭 WacOS。

> **非官方项目。** 本项目与 WacOS 作者 renzyxx、Apple Inc. 均无隶属关系。仓库只包含启动器自身的代码，不包含、也不再分发 WacOS 的源码或二进制文件。

[English](#english) · [功能](#功能) · [使用](#使用) · [编译](#编译) · [发布包](#发布包) · [设计](#设计) · [许可证](#许可证)

![深色主题](docs/screenshots/public-dark.png)

## 功能

- 启动、停止、重启 WacOS，实时显示主进程数量、构建版本与运行状态。
- 意外退出后自动重启：10 分钟内最多 3 次，可在界面中关闭。
- 中英文界面一键切换；已经出现在窗口里的历史日志也会跟随切换，不需要重启。
- 暖纸白 / 近黑两套主题，跟随配置保存；状态用文字、形状和明暗表达，不依赖颜色。
- 单实例运行；第二次启动会唤醒已有窗口，不会产生重复进程。
- 关闭窗口时释放定时器、日志事件和 ToolTip；启动器退出不影响 WacOS。
- 全部界面自绘，使用系统自带 .NET Framework 4.x，不安装运行时、不写入注册表、不需要管理员权限。

## 使用

1. 下载 `WacOSLauncher-v1.4.8.exe`，或解压 `WacOSLauncher-v1.4.8-portable.zip`。
2. 把 `WacOSLauncher.exe` 放到 WacOS 解压目录根部，或安装后的 `%LOCALAPPDATA%\Programs\WacOS` 目录。
3. 双击运行。

命令行参数：

```text
WacOSLauncher.exe --start
WacOSLauncher.exe --stop
WacOSLauncher.exe --restart
WacOSLauncher.exe --status
WacOSLauncher.exe --status --out result.txt
```

配置和日志位置：

```text
%LOCALAPPDATA%\WacOSLauncher\config.ini
%LOCALAPPDATA%\WacOSLauncher\launcher.log
```

## 编译

要求 Windows 10/11 与 PowerShell 7；编译器使用系统自带的 .NET Framework 4.x `csc.exe`，不下载 NuGet 包。

```powershell
pwsh -NoProfile -File .\build.ps1
```

输出：`bin\WacOSLauncher.exe`。`build.ps1` 使用 UTF-8，Windows PowerShell 5.1 可能因无 BOM 的 UTF-8 解析失败，建议用 `pwsh`。

## 发布包

每个稳定版本同时提供两种形式：

- **EXE**：单文件绿色版，下载后直接运行。
- **ZIP**：`portable` 便携包（EXE + 说明 + 许可证）与 `source` 源码包（完整源码、图标、构建脚本）。

`SHA256SUMS.txt` 给出每个资产的校验值。Release 页面同时提供 GitHub 自动生成的源码归档。

## 目录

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
assets/wacos.ico         项目自有 W 图标（多尺寸）
docs/                    验证记录与截图
app.manifest
build.ps1
```

## 设计

- 40px 外边距、01 / 02 / 03 分节，控制区为 640×164 圆角卡；窗口 726×749。
- 暖纸白 / 近黑双主题；浅色日志为暖白底深色字，深色日志为近黑底米白字。
- `LogText` 把日志模板编译成中→英、英→中两组正则，语言切换时重绘已有日志，同时保留 PID、退出码、时长、版本号和路径等参数。
- 状态刷新在后台线程完成，6 秒缓存；空闲时不轮询磁盘。
- 自绘控件保留 `AccessibleRole` / `AccessibleName`、Tab 顺序、键盘空格/回车激活和焦点框。

### 关于图标

本项目使用的是仓库自有的 **W 标记**，不是 WacOS 官方 logo。WacOS 官方 logo 版权归原作者，且上游项目为 source-available、并非 open source；为避免未经许可再分发，本仓库和 Release 资产均不包含官方 logo。若你持有官方授权，可以自行替换 `assets/wacos.ico` 并重新构建。

## 验证

v1.4.8 的构建、单实例、状态查询、主题切换、中英文切换、历史日志双语回放和自动重启均已验证，详见 [docs/verification.md](docs/verification.md)。

## English

WacOS Launcher is an independent, single-file launcher for the WacOS desktop shell. It requires no administrator rights and no extra runtime. It is **not** an official WacOS project and does not bundle or redistribute WacOS code or binaries. The repository and release assets use the project's own W mark, not the official WacOS logo. Code is released under the MIT License.

## 许可证

代码与仓库内自有素材使用 [MIT License](LICENSE)。WacOS 名称、官方 logo 及其他上游素材的权利归其各自所有者；本项目不包含这些官方素材。
