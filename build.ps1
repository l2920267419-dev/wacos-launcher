# 编译 WacOS 启动器（.NET Framework 4.x，系统自带，无需额外运行时）
$ErrorActionPreference = 'Stop'
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$srcRoot = Join-Path $dir 'src'
$srcs = @(
    Get-ChildItem -LiteralPath $srcRoot -Recurse -Filter *.cs -File |
        Sort-Object FullName |
        ForEach-Object { $_.FullName }
)
$manifest = Join-Path $dir 'app.manifest'
$ico = Join-Path $dir 'assets\wacos.ico'
$outDir = Join-Path $dir 'bin'
$exe = Join-Path $outDir 'WacOSLauncher.exe'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fx = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'

if (-not (Test-Path -LiteralPath $csc)) { throw "找不到 csc.exe：$csc" }
if ($srcs.Count -eq 0) { throw "src 目录里没有 .cs 文件：$srcRoot" }
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

if (-not (Test-Path -LiteralPath $ico)) { throw "找不到项目图标：$ico" }

$args2 = @(
    '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+', '/codepage:65001',
    "/win32manifest:$manifest",
    "/r:$fx\System.dll",
    "/r:$fx\System.Drawing.dll",
    "/r:$fx\System.Windows.Forms.dll",
    "/r:$fx\System.Management.dll",
    "/win32icon:$ico"
)
$args2 += "/out:$exe"
$args2 += $srcs

& $csc @args2
if ($LASTEXITCODE -ne 0) { throw "编译失败（csc 退出码 $LASTEXITCODE）" }

$info = Get-Item -LiteralPath $exe
"OK: $($info.FullName)  $([math]::Round($info.Length / 1KB, 1)) KB  $($info.LastWriteTime)"
