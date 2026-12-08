# 更新记录

## v1.4.10

- 启动器不再只认 `%LOCALAPPDATA%\Programs\WacOS`：依次通过 `WACOS_HOME`、卸载注册表 `InstallLocation`、默认目录和启动器相对目录查找 WacOS，搬到 `D:\WacOS` 或任意目录后也能正确显示 `installed=1` 与 Shell 路径。
- `build.ps1` 不再写死 `C:\Windows\Microsoft.NET\Framework64`：优先 `Framework64`，缺少时回退 `Framework`，支持 32 位/64 位构建机；源码改为 UTF-8 BOM，Windows PowerShell 5.1 也能解析。
- 明确兼容范围：启动器 Windows 10/11 x64；WacOS 本体仍要求 Windows 11 22H2 x64；不支持 32 位 Windows、macOS、Linux。
- 版本更新为 1.4.10.0，重新构建并验证 `--status` 能从启动器所在目录之外定位 WacOS。
- 发布 v1.4.10 Release：单文件、便携包、源码包、GitHub patch 与 SHA256 校验。

## v1.4.9

- 修复“退出 WacOS 没有按时退出”：正常退出等待从 25 秒缩短为 15 秒，超时且进程表中仍有 `WacOSShell` 时自动强制结束，不再只弹提示框。
- 停止判定改为以进程表为准，避免窗口句柄 / WMI 把卡住的主进程误判成辅助进程而提前判定“已停止”。
- 强制结束写入 `launcher.log`；正常退出继续走 WacOS 自己的桌面恢复流程。
- 版本更新为 1.4.9.0，重新构建并验证正常退出、卡死强制结束、启动与停止回归。

## v1.4.8

- 拆分核心与控件源码：`Core.cs` 拆为 `Env / Config / Log / ShellInfo / ShellManager`，`Controls.cs` 拆为 `Gfx / RoundedButton / BrandMark / CardPanel / StatusCard / SwitchControl / LogView`。
- `LogView` 增加双语显示缓存，只在追加日志或切换语言时重算；绘制时不再重复正则匹配。
- 行为、布局与窗口尺寸保持不变；重新构建并完成回归。
- 开源发布版改用项目自有 W 图标，不含 WacOS 官方 logo。

## v1.4.7

- 日志正文随中英文切换：新增 `LogText`，编译中→英、英→中日志模板正则，保留 PID、退出码、时长、版本号和路径参数。
- 切换语言后，窗口内已有日志与新增日志一起切换；日志文件仍按写入时语言保存。

## v1.4.6

- `02 / 控制` 改为 640×164 圆角控制卡，重排运行区与维护区。
- 自动重启行收进卡片底部，文案改为“意外退出后自动重启 / 10 分钟内 · 最多 3 次”。

## v1.4.5

- EXE / 任务栏 / 标题栏 / 品牌块统一图标。
- 修复任务栏 iconcache 导致的旧图标残留。

## v1.4.4

- 窗口收口为 720×720；日志区扩到 124；右上主题 / 语言按钮改为 40×40；状态卡增加细分隔线。

## v1.4.3

- 改为暖纸白 / 近黑的 Swiss / Minimalism 编辑部式布局，40px 外边距、01 / 02 / 03 分节。
