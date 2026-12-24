# Builds the program with the C# compiler that ships with Windows. No other tools are needed.
$ErrorActionPreference = 'Stop'
$fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$src = "$PSScriptRoot\src"
$out = "$PSScriptRoot\build"
New-Item -ItemType Directory -Force $out | Out-Null

# Fonts are embedded as WPF resources; the resource name must match the assembly name.
$w = New-Object System.Resources.ResourceWriter "$out\fonts.resources"
foreach ($f in 'Inter-Regular.ttf', 'Inter-Medium.ttf', 'Inter-SemiBold.ttf', 'InterDisplay-Bold.ttf', 'LICENSE.txt') {
    $stream = New-Object System.IO.MemoryStream (, [System.IO.File]::ReadAllBytes("$src\fonts\$f"))
    $w.AddResource('fonts/' + $f.ToLowerInvariant(), [System.IO.Stream]$stream)
}
$w.Generate(); $w.Close()

$opt = @('-nologo', '-nowarn:618', '-codepage:65001', '-target:winexe', '-platform:x64', '-optimize', "-lib:$fx\WPF",
    '-r:PresentationCore.dll', '-r:PresentationFramework.dll', '-r:WindowsBase.dll', '-r:System.Xaml.dll', '-r:System.Runtime.Serialization.dll',
    "-resource:$src\ui.xaml,ui.xaml", "-resource:$out\fonts.resources,PrecisionGpuControl.g.resources",
    "-win32icon:$src\icons\app.ico", "-win32manifest:$src\app.manifest", "-out:$out\PrecisionGpuControl.exe")
foreach ($i in 'app', 'on', 'off', 'on-sleep', 'off-sleep') { $opt += "-resource:$src\icons\$i.ico,$i.ico" }
& "$fx\csc.exe" $opt "$src\Core.cs" "$src\Ui.cs" "$src\Lang.cs" "$src\Monitor.cs" "$src\Updates.cs"
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

Move-Item -Force "$out\PrecisionGpuControl.exe" "$out\Dell Precision GPU Control.exe"
Remove-Item "$out\fonts.resources"
Write-Host "Done: $out\Dell Precision GPU Control.exe"
