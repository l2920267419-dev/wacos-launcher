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

# 32 位 Windows 只有 Framework，64 位 Windows 优先 Framework64；
# 不写死 C:\ 路径，也不要求构建机必须是 64 位。
$csc = $null
$fx = $null
foreach ($frameworkName in @('Framework64', 'Framework')) {
    $frameworkRoot = Join-Path $env:WINDIR ("Microsoft.NET\{0}" -f $frameworkName)
    if (-not (Test-Path -LiteralPath $frameworkRoot)) { continue }
    $candidate = Get-ChildItem -LiteralPath $frameworkRoot -Directory -Filter 'v4.*' -ErrorAction SilentlyContinue |
        Sort-Object Name -Descending |
        ForEach-Object { Join-Path $_.FullName 'csc.exe' } |
        Where-Object { Test-Path -LiteralPath $_ } |
        Select-Object -First 1
    if ($candidate) {
        $csc = $candidate
        $fx = Split-Path -Parent $candidate
        break
    }
}

if (-not $csc) { throw "找不到 .NET Framework 4.x 的 csc.exe；请安装 .NET Framework 4.x（Windows 10/11 自带）。" }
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
