param()
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$manifestPath=Join-Path $projectRoot 'Documentation/Package-v22.json'
$manifest=Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
$archive=Join-Path $projectRoot ('Builds/'+$manifest.archive)
if((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $manifest.sha256){throw 'Archive changed after packaging.'}
$relative='Builds/PackageSmoke-v22-'+$manifest.sha256.Substring(0,8)
$extracted=Join-Path $projectRoot $relative
if(Test-Path -LiteralPath $extracted){$relative+='-'+[DateTime]::UtcNow.ToString('yyyyMMddHHmmssfff');$extracted=Join-Path $projectRoot $relative}
if(Test-Path -LiteralPath $extracted){throw 'Extraction must start in a fresh directory.'}
Expand-Archive -LiteralPath $archive -DestinationPath $extracted
$assemblyHash=(Get-FileHash -LiteralPath (Join-Path $extracted 'TheThirdDoor_Data/Managed/Assembly-CSharp.dll') -Algorithm SHA256).Hash
if($assemblyHash -ne $manifest.assemblySHA256){throw 'Extracted assembly mismatch.'}
$artCount=0
foreach($art in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Design/Illustrations') -Filter *.png){
    if((Get-FileHash -LiteralPath (Join-Path $extracted ('Art/'+$art.Name)) -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $art.FullName -Algorithm SHA256).Hash){throw ('Extracted artwork mismatch: '+$art.Name)}
    $artCount++
}
if($artCount -ne 4){throw 'Expected the four existing production images.'}
$scenario='v22-office-ending-loop-en'
& (Join-Path $PSScriptRoot 'Test-Demo.ps1') -PreviewDirectory $relative -Scenarios @($scenario)
$lines=Get-Content -LiteralPath (Join-Path $extracted ('QA/'+$scenario+'/checks.txt'))
$passed=@($lines | Where-Object {$_ -match '^PASS'}).Count
if($passed -lt 500 -or ($lines | Where-Object {$_ -match '^FAIL'})){throw 'Extracted full journey did not pass.'}
$manifest.extractedSmokeTest=[ordered]@{status='Passed';scenario=$scenario;passed=$passed;assemblySHA256=$assemblyHash;allFourImagesMatchSource=$true;freshExtractionDirectory=$relative;cleanMachine=$false}
$oldArchive=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v21_Preview.zip'
if((Get-FileHash -LiteralPath $oldArchive -Algorithm SHA256).Hash -ne 'D8C92D0E2F2439C0B386B3BCF5C5B9FB208F2414E1BACFE272A42D2E2828A4B4'){throw 'The previous V21 archive changed.'}
$manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $manifestPath -Encoding UTF8
Write-Output ('EXTRACTED PACKAGE / PASS / '+$passed+' checks / '+$relative)
