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
$texts = Join-Path $work 'lang.tsv'
New-Item -ItemType Directory -Path $work | Out-Null

try {
    $catalog = Join-Path $work 'models.tsv'
    $data = Get-Content "$PSScriptRoot/src/data/models.json" -Raw -Encoding UTF8 | ConvertFrom-Json
    $arch = @{}
    foreach ($gpu in $data.gpu_reference) { $arch[$gpu.gpu] = $gpu.architecture }
    $seen = @{}
    $records = foreach ($model in $data.models) {
        foreach ($v in $model.variants) {
            $key = "$($model.model)/$($v.gpu)"
            if (!$model.model -or !$arch[$v.gpu] -or $seen[$key] -or $v.vram_gb -le 0) { throw "Invalid model: $key" }
            $seen[$key] = $true
            $fields = @($model.model,$v.gpu,$arch[$v.gpu],$v.memory,$v.vram_gb,$v.tgp_w,$v.base_mhz,$v.boost_mhz)
            if ($fields -match '[\t\r\n]') { throw "Invalid fields: $key" }
            $fields -join "`t"
        }
    }
    if (!$records) { throw 'Empty GPU database' }
    $records | Set-Content $catalog -Encoding UTF8
    # ConvertFrom-Json rejects keys that differ only in case
    Add-Type -AssemblyName System.Web.Extensions
    $json = [System.Web.Script.Serialization.JavaScriptSerializer]::new()
    $ru = $json.DeserializeObject([System.IO.File]::ReadAllText("$src\lang\ru.json"))
    $uk = $json.DeserializeObject([System.IO.File]::ReadAllText("$src\lang\uk.json"))
    $extra = Compare-Object @($ru.Keys) @($uk.Keys) -CaseSensitive
    if ($extra) { throw "Translation keys differ: $($extra.InputObject -join '; ')" }
    $lines = foreach ($key in $ru.Keys) {
        $fields = @($key,$ru[$key],$uk[$key])
        if ([string]::IsNullOrWhiteSpace($key) -or !$ru[$key] -or !$uk[$key] -or $fields -match '[\t\r\n]') { throw "Invalid translation: $key" }
        $fields -join "`t"
    }
    if (!$lines) { throw 'Empty translations' }
    $lines | Set-Content $texts -Encoding UTF8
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
        "-resource:$catalog,models.tsv", "-resource:$texts,lang.tsv", "-resource:$src\ui\main.xaml,ui.xaml", "-resource:$resources,PrecisionGpuControl.g.resources",
        "-win32icon:$src\icons\app.ico", "-win32manifest:$src\app.manifest", "-out:$binary")
    foreach ($i in 'app', 'on', 'off', 'on-sleep', 'off-sleep') { $opt += "-resource:$src\icons\$i.ico,$i.ico" }
    $sources = Get-ChildItem -LiteralPath $src -Filter *.cs -File -Recurse | Sort-Object FullName | Select-Object -ExpandProperty FullName
    & "$fx\csc.exe" $opt @sources
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

    Move-Item -LiteralPath $binary -Force -Destination $target
} finally {
    foreach ($path in $binary, $resources, $catalog, $texts) {
        if (Test-Path -LiteralPath $path -PathType Leaf) { Remove-Item -LiteralPath $path }
    }
    [System.IO.Directory]::Delete($work)
}
Write-Host "Done: $target"
