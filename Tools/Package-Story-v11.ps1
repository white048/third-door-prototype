param()
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$preview=Join-Path $projectRoot 'Builds/Constructivist-v11'
$assembly=Get-Item -LiteralPath (Join-Path $preview 'TheThirdDoor_Data/Managed/Assembly-CSharp.dll')
$sources=Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets') -Recurse -Filter *.cs
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $assembly.LastWriteTimeUtc}){throw 'Source is newer than the preview assembly.'}
$editor=Get-Item -LiteralPath (Join-Path $PSScriptRoot '.build/EditorCheck.dll')
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $editor.LastWriteTimeUtc}){throw 'Editor compilation is stale.'}
$hash=(Get-FileHash -LiteralPath $assembly.FullName -Algorithm SHA256).Hash
$matrix=Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Story-v11-Matrix.psd1')
$cases=@();$nativeTotal=0
foreach($case in $matrix.Cases){
    $report=Get-Item -LiteralPath (Join-Path $preview ('QA/'+$case.Name+'/checks.txt'))
    if($report.LastWriteTimeUtc -lt $assembly.LastWriteTimeUtc){throw ('Stale native check: '+$case.Name)}
    $lines=Get-Content -LiteralPath $report.FullName
    $passed=@($lines | Where-Object {$_ -match '^PASS'}).Count
    $failed=@($lines | Where-Object {$_ -match '^FAIL'}).Count
    if($failed -ne 0 -or $passed -lt 15){throw ('Incomplete native check: '+$case.Name)}
    $log=Get-Content -LiteralPath (Join-Path $projectRoot ('Logs/Demo-'+$case.Name+'.log')) -Raw
    if($log -notmatch 'DEMO_VALIDATION / PASS'){throw ('Player did not finish: '+$case.Name)}
    $cases += [ordered]@{scenario=$case.Name;passed=$passed;failed=$failed;resolution=($case.Width.ToString()+'x'+$case.Height);missingArtFallback=$case.Fallback}
    $nativeTotal+=$passed
}
$modelPath=Join-Path $projectRoot 'Documentation/Model-witnesses.txt'
$modelReport=Get-Item -LiteralPath $modelPath
$model=Get-Content -LiteralPath $modelPath -Raw
if($model -notmatch 'RELATIONSHIP MODEL / PASS'){throw 'Model report missing.'}
function Count-Matches([string]$pattern){$match=[regex]::Match($model,$pattern);if(!$match.Success){throw ('Missing count '+$pattern)};return [int]$match.Groups[1].Value}
$story=Count-Matches 'Story V11 checks: (\d+)'
$legacy=Count-Matches 'Legacy compatibility checks: (\d+)'
$dispatch=Count-Matches 'Dispatch V8 checks: (\d+)'
$deck=Count-Matches 'Case deck V9 checks: (\d+)'
$textReport=Get-Item -LiteralPath (Join-Path $projectRoot 'Documentation/Story-text-verification.txt')
$textMatch=[regex]::Match((Get-Content -LiteralPath $textReport.FullName -Raw),'STORY TEXT V11 / PASS / checks=(\d+) / distinct reachable afterwords=(\d+)')
if(!$textMatch.Success -or [int]$textMatch.Groups[2].Value -lt 6){throw 'Authored text certificates missing.'}
foreach($path in @('Assets/ThirdDoor/Scripts/StoryCaseText.cs','Tools/StoryTextProbe.cs','Tools/StoryTests.cs')){if((Get-Item -LiteralPath (Join-Path $projectRoot $path)).LastWriteTimeUtc -gt $textReport.LastWriteTimeUtc){throw ('Text verification stale: '+$path)}}
foreach($name in @('RelationshipRun','CorrespondenceRun','OfficeRun','RelationshipSave','DispatchRun','DispatchSave','CaseDeckRun','CaseDeckSave','StoryRun')){
    if((Get-Item -LiteralPath (Join-Path $projectRoot ('Assets/ThirdDoor/Scripts/'+$name+'.cs'))).LastWriteTimeUtc -gt $modelReport.LastWriteTimeUtc){throw ('Model report stale: '+$name)}
}
if(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*Tests.cs' | Where-Object {$_.LastWriteTimeUtc -gt $modelReport.LastWriteTimeUtc}){throw 'Tests changed after the model report.'}
$summary=[ordered]@{
    version='11.0';date=[DateTime]::UtcNow.ToString('o');engine='2022.3.62f3'
    build='Original Windows player resources with newly compiled project assembly'
    runtimeCompilation='Passed';editorCodeCompilation='Passed with pinned Unity references'
    freshUnityBuild='Not completed; inherited Windows preview player used'
    assemblySHA256=$hash;nativePassed=$nativeTotal;nativeScenarioCount=$cases.Count;cases=$cases
    model=[ordered]@{passed=($story+$legacy+$dispatch+$deck);storyV11Passed=$story;caseDeckV9AndV10Passed=$deck;dispatchV8Passed=$dispatch;legacyCompatibilityPassed=$legacy;storyJourneys=247;storyRandomJourneys=240}
    text=[ordered]@{checks=[int]$textMatch.Groups[1].Value;distinctReachableAfterwords=[int]$textMatch.Groups[2].Value;bothLanguages=$true;method='Authored text compiled against real model routes; location/contact/guarantee checks are repeated across saves, not independent playtest observations'}
    story=[ordered]@{namedCharacters=2;sharedOpening=1;secondSceneVariants=5;thirdSceneVariants=5;majorSharedAfterwords=6;endingSlots=7;cause='Actual resolved actions; equipped preset names have no effect';locationPersistsAcrossSwaps=$true;immutableRecordStamps=$true;checkedOriginalHasMechanicalEffect=$true;recipientPriorityChanges=$true;finalHearingWindowChanges=$true;saveVersion=4;oldSaveRulesPreserved=$true}
    deck=[ordered]@{candidateCards=9;equippedCards=5;scenes=3;usesPerScene=1;maximumSwapsBetweenScenes=1;randomDraw=$false;newCurrencies=0;newMetaSystems=0}
    visual=[ordered]@{newBitmapAssets=0;existingImages=4;changed='Character names on doors; scene note on hand; actual place/contact/correction on workplan; longer dialogue and strip typography';referenceCollectionDistributed=$false}
    scope='Eleven V11 native scenarios include paper, pacing, task, corrected guarantee, same-hand basic play, a custom mixed hand, a one-card change of approach that preserves the desk, real title Continue, 4:3, 1080p and missing art. Full story strips are scanned in both languages with virtualization active. Four selected older-rule regressions cover V10, V9, V8 and earlier save continuation. Model tests include complete authored journeys, preview side effects, frozen records, deep copies, corrupt-save rejection and deterministic random journeys. These are behavior checks, not player win rates, fun ratings or a proof of global balance. The V10 bounded deck study remains historical evidence and is not relabelled as a V11 study. No human blind test, clean-machine test or Steam submission.'
}
$summaryPath=Join-Path $projectRoot 'Documentation/QA-results.json'
$summary | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $summaryPath -Encoding UTF8
$gallery=Join-Path $projectRoot 'Documentation/Preview'
New-Item -ItemType Directory -Force -Path $gallery | Out-Null
$shots=[ordered]@{
    'StoryHand-v11'='v11-office-room-en/30-deck-scene-1.png'
    'StoryDesk-v11'='v11-office-room-en/42-person-1-0.png'
    'StoryContact-v11'='v11-office-task-cn/42-person-1-1.png'
    'StoryCorrection-v11'='v11-office-correction-cn/42-person-1-0.png'
    'StoryHandoff-v11'='v11-office-task-cn/33-task-handoff-reaction.png'
    'StoryDeskPlan-v11'='v11-office-turn-en/40-story-workplan-2.png'
    'StoryAfterword-v11'='v11-office-turn-en/36-story-afterword.png'
}
foreach($shot in $shots.GetEnumerator()){
    $from=Join-Path $preview ('QA/'+$shot.Value)
    Copy-Item -LiteralPath $from -Destination (Join-Path $gallery ($shot.Key+'.png')) -Force
}
$documents=[ordered]@{
    'Documentation/README_DEMO-v11.txt'='README_DEMO.txt'
    'Documentation/Story-Route-Map-v11.txt'='StoryRouteMap.txt'
    'Documentation/Playtest-v11.txt'='PlaytestGuide.txt'
    'Documentation/QA-results.json'='Verification.json'
    'Documentation/Model-witnesses.txt'='ModelVerification.txt'
    'Documentation/Story-text-verification.txt'='StoryTextVerification.txt'
    'Tools/Story-v11-Matrix.psd1'='VerificationMatrix.psd1'
    'Assets/Resources/Audio/README_FREESOUND_LIST.md'='AudioCredits.txt'
    'Assets/Resources/Design/Display-LICENSE.txt'='FontLicense.txt'
}
foreach($document in $documents.GetEnumerator()){Copy-Item -LiteralPath (Join-Path $projectRoot $document.Key) -Destination (Join-Path $preview $document.Value) -Force}
$launcher='@echo off'+"`r`n"+'start "The Third Door" "%~dp0TheThirdDoor.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900'+"`r`n"
[IO.File]::WriteAllText((Join-Path $preview 'PlayDemo.cmd'),$launcher,[Text.Encoding]::ASCII)
$expected=@{'TheThirdDoor_Data/Managed/Assembly-CSharp.dll'=$hash;'Verification.json'=(Get-FileHash -LiteralPath $summaryPath -Algorithm SHA256).Hash}
foreach($art in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Design/Illustrations') -Filter *.png){
    $artHash=(Get-FileHash -LiteralPath $art.FullName -Algorithm SHA256).Hash
    if((Get-FileHash -LiteralPath (Join-Path $preview ('Art/'+$art.Name)) -Algorithm SHA256).Hash -ne $artHash){throw ('Stale art '+$art.Name)}
    $expected['Art/'+$art.Name]=$artHash
}
$archivePath=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v11_Preview.zip'
$temporary=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v11_Preview.partial.zip'
$files=Get-ChildItem -LiteralPath $preview | Where-Object {$_.Name -ne 'QA'} | ForEach-Object {$_.FullName}
Compress-Archive -LiteralPath $files -DestinationPath $temporary -Force -CompressionLevel Optimal
$zip=[IO.Compression.ZipFile]::OpenRead($temporary)
try{
    foreach($path in $expected.Keys){
        $entry=$zip.Entries | Where-Object {$_.FullName.Replace('\','/') -eq $path}
        if(!$entry){throw ('Missing ZIP entry '+$path)}
        $stream=$entry.Open();$sha=[Security.Cryptography.SHA256]::Create()
        try{$entryHash=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','')}finally{$stream.Dispose();$sha.Dispose()}
        if($entryHash -ne $expected[$path]){throw ('ZIP checksum mismatch '+$path)}
    }
    foreach($name in @('PlayDemo.cmd','TheThirdDoor.exe','README_DEMO.txt','StoryRouteMap.txt','PlaytestGuide.txt')){if(!($zip.Entries | Where-Object {$_.FullName -eq $name})){throw ('Missing launch/document file '+$name)}}
}finally{$zip.Dispose()}
$buildRoot=[IO.Path]::GetFullPath((Join-Path $projectRoot 'Builds'))+[IO.Path]::DirectorySeparatorChar
foreach($target in @($temporary,$archivePath)){if(![IO.Path]::GetFullPath($target).StartsWith($buildRoot,[StringComparison]::OrdinalIgnoreCase)){throw 'Archive path escaped Builds.'}}
Move-Item -LiteralPath $temporary -Destination $archivePath -Force
$packageHash=(Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash
($packageHash+'  '+[IO.Path]::GetFileName($archivePath)) | Set-Content -LiteralPath ($archivePath+'.sha256') -Encoding UTF8
$manifest=[ordered]@{version='11.0';sourceBaseCommit='84c6cf0414f38a633b9774514e66e45347ac2bb2';sourceBranch='codex/story-echoes-v11';archive=[IO.Path]::GetFileName($archivePath);sha256=$packageHash;assemblySHA256=$hash;bytes=(Get-Item -LiteralPath $archivePath).Length;zipEntryChecksumsVerified=$true;nativePassed=$nativeTotal;modelPassed=$summary.model.passed;extractedSmokeTest='Pending';previousV10ArchivePreserved=$true}
$manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $projectRoot 'Documentation/Package-v11.json') -Encoding UTF8
Write-Output ('PACKAGED / '+$archivePath)
Write-Output ('MODEL / '+$summary.model.passed+'; NATIVE / '+$nativeTotal+'; CASES / '+$cases.Count)
Write-Output ('ASSEMBLY SHA256 / '+$hash)
Write-Output ('PACKAGE SHA256 / '+$packageHash)
