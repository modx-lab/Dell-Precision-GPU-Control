param([switch]$Hardware)
$ErrorActionPreference = 'Stop'
$binary = Join-Path $PSScriptRoot '../build/Dell Precision GPU Control.exe'
$app = [Reflection.Assembly]::LoadFile((Resolve-Path $binary).Path)
$parse = $app.GetType('GpuMetrics').GetMethod('Parse')
$m = $parse.Invoke($null, @('12.5,62,0,1200,5001',5))
if ($m.Watts -ne 12.5 -or $m.Load -ne 0 -or ![double]::IsNaN($m.Bus)) { throw 'Basic metrics' }
if ($null -ne $parse.Invoke($null, @('1,2',5))) { throw 'Incomplete CSV' }
$m = $parse.Invoke($null, @('N/A,60,4,900,600,128,4096,3,0,0,Active,Active,No,No,Active,No',16))
if (![double]::IsNaN($m.Watts) -or $m.TotalMiB -ne 4096 -or [int]$m.Events -ne 69) { throw 'Full metrics' }
Write-Output 'CSV tests passed'
if ($Hardware) {
    if ($app.GetType('Sys').GetMethod('Asleep').Invoke($null,@())) { throw 'GPU asleep, skipped' }
    $pci = & "$env:windir\System32\nvidia-smi.exe" -i 0 --query-gpu=pci.bus_id --format=csv,noheader
    if ($LASTEXITCODE -ne 0) { throw 'No PCI address' }
    $m = $app.GetType('Nvml').GetMethod('Read').Invoke($null,@([string]$pci))
    if (!$m -or $m.TotalMiB -le 0) { throw 'NVML failed' }
    $reader = [Activator]::CreateInstance($app.GetType('SensorReader'))
    $params = [object[]]@('invalid-pci-id','')
    $fallback = $reader.GetType().GetMethod('Read').Invoke($reader,$params)
    if (!$fallback -or $fallback.TotalMiB -ne $m.TotalMiB) { throw 'SMI fallback failed' }
    Write-Output 'NVML and SMI fallback passed'
}
