$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$CscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (-not (Test-Path $CscPath)) {
    Write-Error "未找到 .NET Framework 4.x 编译器: $CscPath"
    exit 1
}

$OutExe = Join-Path $Root "DellMonitorControl.exe"
$SourceFiles = Get-ChildItem (Join-Path $Root "src") -Filter "*.cs" | Select-Object -ExpandProperty FullName

if (-not $SourceFiles -or $SourceFiles.Count -eq 0) {
    Write-Error "未找到 src\*.cs 源文件"
    exit 1
}

Write-Host "正在使用 csc.exe 编译 DellMonitorControl..." -ForegroundColor Cyan

$Args = @(
    "/nologo",
    "/target:winexe",
    "/optimize+",
    "/utf8output",
    "/platform:anycpu",
    "/out:$OutExe",
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Web.Extensions.dll"
) + $SourceFiles

& $CscPath @Args

if ($LASTEXITCODE -ne 0) {
    Write-Error "编译失败，退出码: $LASTEXITCODE"
    exit $LASTEXITCODE
}

$Info = Get-Item $OutExe
Write-Host ("编译成功: {0} ({1:N1} KB)" -f $Info.FullName, ($Info.Length / 1KB)) -ForegroundColor Green
