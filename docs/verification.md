# 验证记录

版本：**v1.4.10**
平台：Windows 11 x64，.NET Framework 4.x，PowerShell 7

## v1.4.10 兼容性

- `build.ps1` 在 `Framework64` 存在时使用 64 位 csc；删除/缺失 `Framework64` 时回退 `Framework` 的 4.x csc，编译输出仍为 AnyCPU。
- 从临时目录运行 `bin\WacOSLauncher.exe --status`：`state=running`、`installed=1`、`shell=D:\WacOS\bin\WacOSShell.exe`，证明不依赖启动器放在 WacOS 根目录。
- `WACOS_HOME` 可覆盖安装目录；未设置时通过 `HKCU\...\Uninstall\WacOS\InstallLocation` 找到 `D:\WacOS`。
- 无效的 `WACOS_HOME` 不会覆盖有效注册表路径；仍能回退到默认目录或相对目录。
- 启动器仍为单文件、免管理员、无额外 DLL；WacOS 本体仍要求 Windows 11 22H2 x64。

## v1.4.9 停止兜底

- 针对无窗口、无 `ShellMensagens` 的残留 WacOSShell 进程，`--stop` 在 15 秒后自动强制结束 2 个进程，退出码 0。
- 健康 WacOS 点击“退出 WacOS”后正常退出，Windows 桌面恢复，日志记录 `WacOS 已退出，Windows 桌面已恢复。`
- 停止判定以进程表为准；即使 `Scan` 将主进程误判为辅助进程，只要 WacOSShell 存在就不会提前返回成功。
- 强制结束与正常退出均写入 `launcher.log`。

## 构建

- 从干净目录执行 `pwsh -NoProfile -File .\build.ps1`，退出码 0。
- 源码按 `src\**\*.cs` 递归收集，`/optimize+`、`/codepage:65001`、`/platform:anycpu`。
- 输出为单文件 `bin\WacOSLauncher.exe`，无额外 DLL、无 NuGet 依赖。
- 构建脚本不读取、不提取、不嵌入任何 WacOS 官方资源。

## 功能回归

| 项目 | 结果 |
|---|---|
| 首次启动 | 正常显示窗口，读取配置与日志 |
| 单实例 | 第二次启动退出码 0，窗口数量保持 1 |
| `--status` | 正常输出实例数、主进程数与构建版本 |
| `--start` / `--stop` / `--restart` | 均作用于 WacOSShell，不误伤启动器 |
| 深色 / 浅色主题 | 切换即时生效并写入配置 |
| 中文 / 英文 | 按钮、状态卡、日志区文案全部切换 |
| 历史日志双语 | 英文界面下已有中文日志全部转英文；切回中文后恢复中文 |
| 自动重启 | 关闭开关后不再守护；开启时按 10 分钟 3 次上限执行 |
| 关闭窗口 | 定时器、日志事件、ToolTip 释放；WacOS 继续运行 |
| 高 DPI | 在 100% 与 125% 缩放下布局无重叠、无截断 |

## 二进制检查

- EXE 为单文件，无外部依赖。
- 内嵌图标为项目自有 W 标记，不包含 WacOS 官方 logo。
- 不含本机绝对路径、开发机 PID、临时目录或本地构建路径。
- 仓库中不含 `bin/`、`archive/`、`previews/` 或日志文件。

## 发布检查

- 完整包 EXE 与 ZIP 均已解压复核；两者均为 1,249 文件，文件清单与 README 一致。
- 两个完整包的 SHA-256 与 Release 页一致。
- 启动器源码、构建脚本和文档保留在仓库，不单独作为 Release 资产发布。
- 完整包按上游 WacOS 条款分发；启动器代码仍为 MIT。