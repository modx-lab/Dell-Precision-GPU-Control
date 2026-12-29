# Uses the C# compiler included in Windows
$ErrorActionPreference = 'Stop'
$fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$src = "$PSScriptRoot\src"
$out = "$PSScriptRoot\build"
New-Item -ItemType Directory -Force $out | Out-Null

$target = Join-Path $out 'Dell Precision GPU Control.exe'
$work = Join-Path $out ('.build-' + [guid]::NewGuid().ToString('N'))
$resources = Join-Path $work 'fonts.resources'
$binary = Join-Path $work 'PrecisionGpuControl.exe'
New-Item -ItemType Directory -Path $work | Out-Null

try {
    # WPF finds embedded fonts by assembly name
    $writer = [System.Resources.ResourceWriter]::new($resources)
    try {
        foreach ($font in 'Inter-Regular.ttf', 'Inter-Medium.ttf', 'Inter-SemiBold.ttf', 'InterDisplay-Bold.ttf', 'LICENSE.txt') {
            $stream = [System.IO.MemoryStream]::new([System.IO.File]::ReadAllBytes("$src\fonts\$font"))
            $writer.AddResource('fonts/' + $font.ToLowerInvariant(), $stream, $true)
        }
    } finally {
        $writer.Dispose()
    }

    $opt = @('-nologo', '-nowarn:618', '-codepage:65001', '-target:winexe', '-platform:x64', '-optimize', "-lib:$fx\WPF",
        '-r:PresentationCore.dll', '-r:PresentationFramework.dll', '-r:WindowsBase.dll', '-r:System.Xaml.dll', '-r:System.Runtime.Serialization.dll',
        "-resource:$src\ui\main.xaml,ui.xaml", "-resource:$resources,PrecisionGpuControl.g.resources",
        "-win32icon:$src\icons\app.ico", "-win32manifest:$src\app.manifest", "-out:$binary")
    foreach ($i in 'app', 'on', 'off', 'on-sleep', 'off-sleep') { $opt += "-resource:$src\icons\$i.ico,$i.ico" }
    $sources = Get-ChildItem -LiteralPath $src -Filter *.cs -File -Recurse | Sort-Object FullName | Select-Object -ExpandProperty FullName
    & "$fx\csc.exe" $opt @sources
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

    Move-Item -LiteralPath $binary -Force -Destination $target
} finally {
    foreach ($path in $binary, $resources) {
        if (Test-Path -LiteralPath $path -PathType Leaf) { Remove-Item -LiteralPath $path }
    }
    [System.IO.Directory]::Delete($work)
}
Write-Host "Done: $target"
