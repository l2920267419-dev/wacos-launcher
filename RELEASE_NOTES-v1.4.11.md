# WacOS build-63 + Launcher v1.4.11 完整包

## 修复

- **灵动岛点击穿透**：`ShellIlhaFundo` 透明玻璃背景窗口原先保留整块 969×642 的鼠标区域，导致顶部大片桌面点不动。`WacOSGuard` 现在把灵动岛本体的实际窗口区域同步到背景，并随展开/收起更新；空白区域恢复点击，灵动岛本身仍可正常打开。
- **默认简体中文**：启动器、安装器和 `Start-WacOS.cmd` 在新建 `%APPDATA%\Shell\ajustes.txt` 时写入 `idioma=zh`；已有配置缺少语言键时只追加默认值，不覆盖用户已选语言。
- **守护自动启动**：启动器启动/重启 WacOS 时自动拉起 `WacOSGuard`；安装器创建登录启动快捷方式，便携包和安装模式都不再依赖手动运行。
- **多安装状态修复**：启动器按当前 WacOS 路径过滤进程，安装版与便携版同时存在时不再互相误报“运行中”。

## 发布文件

只发布两个完整包，二者内容一致：

| 文件 | 大小 | SHA-256 |
|---|---:|---|
| `WacOS-build-63-v1.4.11-full.exe` | 83.52 MiB | `d3091b7062c439e9553b66cabad9f43d09d9f4fcb9dc934e4cac472a58df54e0` |
| `WacOS-build-63-v1.4.11-full.zip` | 83.50 MiB | `3b3740a1d522776ab469c68756cd585622a00e5ca83258d0f6add27e4f27e8e1` |

- ZIP：1,249 个文件，解压后 128.24 MiB；运行 `WacOSLauncher.exe` 或 `Start-WacOS.cmd`。
- EXE：自解压完整包；放到目标目录双击，解压到同目录 `WacOS` 文件夹并启动。
- 启动器版本：`1.4.11.0`；WacOS 核心：`build-63`。

## 兼容范围

- 启动器：Windows 10/11 x64，使用系统自带 .NET Framework 4.x。
- WacOS 本体：Windows 11 22H2（build 22621）及以上 x64。
- 不支持 32 位 Windows、Windows on ARM、Windows Server、macOS、Linux。

## 校验

```powershell
Get-FileHash .\WacOS-build-63-v1.4.11-full.exe -Algorithm SHA256
Get-FileHash .\WacOS-build-63-v1.4.11-full.zip -Algorithm SHA256
```

完整包遵循 WacOS 上游许可、Apple 组件条款及第三方素材条款，不适用本仓库的 MIT License；启动器代码单独以 MIT 发布。
