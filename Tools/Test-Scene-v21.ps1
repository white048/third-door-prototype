param([string]$PreviewDirectory='Builds/Constructivist-v21',[switch]$SkipVerified,[switch]$ContinueAfterFailure)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$preview=Join-Path $projectRoot $PreviewDirectory
$assembly=Get-Item -LiteralPath (Join-Path $preview 'TheThirdDoor_Data/Managed/Assembly-CSharp.dll')
$matrix=Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Scene-v21-Matrix.psd1')
$failures=@()
foreach($case in $matrix.Cases){
    $report=Join-Path $preview ('QA/'+$case.Name+'/checks.txt')
    if($SkipVerified -and (Test-Path -LiteralPath $report) -and (Get-Item -LiteralPath $report).LastWriteTimeUtc -ge $assembly.LastWriteTimeUtc){
        $lines=Get-Content -LiteralPath $report
        $log=Get-Content -LiteralPath (Join-Path $projectRoot ('Logs/Demo-'+$case.Name+'.log')) -Raw
        if(@($lines | Where-Object {$_ -match '^PASS'}).Count -gt 15 -and !($lines | Where-Object {$_ -match '^FAIL'}) -and $log -match 'DEMO_VALIDATION / PASS'){Write-Output ('CURRENT PASS / '+$case.Name);continue}
    }
    try{& (Join-Path $PSScriptRoot 'Test-Demo.ps1') -PreviewDirectory $PreviewDirectory -Scenarios @($case.Name) -Width $case.Width -Height $case.Height -ArtFallback:$case.Fallback}
    catch{if(!$ContinueAfterFailure){throw};$failures+=$case.Name;Write-Warning ($case.Name+': '+$_.Exception.Message)}
}
if($failures.Count -gt 0){throw ('Failed scenarios: '+($failures -join ', '))}
