param()
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$preview=Join-Path $projectRoot 'Builds/Constructivist-v13'
$assembly=Get-Item -LiteralPath (Join-Path $preview 'TheThirdDoor_Data/Managed/Assembly-CSharp.dll')
$sources=Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets') -Recurse -Filter *.cs
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $assembly.LastWriteTimeUtc}){throw 'Source is newer than the preview assembly.'}
$editor=Get-Item -LiteralPath (Join-Path $PSScriptRoot '.build/EditorCheck.dll')
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $editor.LastWriteTimeUtc}){throw 'Editor compilation is stale.'}
$hash=(Get-FileHash -LiteralPath $assembly.FullName -Algorithm SHA256).Hash
$capturePath=Join-Path $projectRoot 'Documentation/Scene-captures-v13.json'
$captures=Get-Content -LiteralPath $capturePath -Raw | ConvertFrom-Json
if($captures.status -ne 'Passed' -or $captures.assemblySHA256 -ne $hash -or $captures.captures.Count -ne 6){throw 'Current scene capture review missing.'}
$matrix=Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Scene-v13-Matrix.psd1')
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
$responsive=Count-Matches 'Responsive V12 checks: (\d+)'
$textReport=Get-Item -LiteralPath (Join-Path $projectRoot 'Documentation/Story-text-verification.txt')
$textMatch=[regex]::Match((Get-Content -LiteralPath $textReport.FullName -Raw),'STORY TEXT V12 / PASS / checks=(\d+) / distinct reachable afterwords=(\d+)')
if(!$textMatch.Success -or [int]$textMatch.Groups[2].Value -lt 8){throw 'Authored text certificates missing.'}
foreach($path in @('Assets/ThirdDoor/Scripts/StoryCaseText.cs','Assets/ThirdDoor/Scripts/ReplyTurnText.cs','Assets/ThirdDoor/Scripts/ReplyTurnRun.cs','Tools/StoryTextProbe.cs','Tools/StoryTests.cs','Tools/ResponsiveTests.cs')){if((Get-Item -LiteralPath (Join-Path $projectRoot $path)).LastWriteTimeUtc -gt $textReport.LastWriteTimeUtc){throw ('Text verification stale: '+$path)}}
foreach($name in @('RelationshipRun','CorrespondenceRun','OfficeRun','RelationshipSave','DispatchRun','DispatchSave','CaseDeckRun','CaseDeckSave','StoryRun','ReplyTurnRun')){
    if((Get-Item -LiteralPath (Join-Path $projectRoot ('Assets/ThirdDoor/Scripts/'+$name+'.cs'))).LastWriteTimeUtc -gt $modelReport.LastWriteTimeUtc){throw ('Model report stale: '+$name)}
}
if(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*Tests.cs' | Where-Object {$_.LastWriteTimeUtc -gt $modelReport.LastWriteTimeUtc}){throw 'Tests changed after the model report.'}
$summary=[ordered]@{
    version='13.0';date=[DateTime]::UtcNow.ToString('o');engine='2022.3.62f3'
    build='Original Windows player resources with newly compiled project assembly'
    runtimeCompilation='Passed';editorCodeCompilation='Passed with pinned Unity references'
    freshUnityBuild='Not completed; inherited Windows preview player used'
    assemblySHA256=$hash;nativePassed=$nativeTotal;nativeScenarioCount=$cases.Count;cases=$cases
    model=[ordered]@{passed=($responsive+$story+$legacy+$dispatch+$deck);responsiveV12Passed=$responsive;responsiveJourneys=189;responsiveRandomJourneys=180;storyV11Passed=$story;caseDeckV9AndV10Passed=$deck;dispatchV8Passed=$dispatch;legacyCompatibilityPassed=$legacy;storyJourneys=247;storyRandomJourneys=240}
    text=[ordered]@{checks=[int]$textMatch.Groups[1].Value;distinctReachableAfterwords=[int]$textMatch.Groups[2].Value;bothLanguages=$true;method='Authored text compiled against real model routes; location/contact/guarantee checks are repeated across saves, not independent playtest observations'}
    story=[ordered]@{namedCharacters=2;sharedOpening=1;secondSceneVariants=5;thirdSceneVariants=5;previousMajorSharedAfterwords=6;endingSlots=7;cause='Actual resolved actions; equipped preset names have no effect';locationPersistsAcrossSwaps=$true;immutableRecordStamps=$true;checkedOriginalHasMechanicalEffect=$true;recipientPriorityChanges=$true;finalHearingWindowChanges=$true;saveVersion=5;oldSaveRulesPreserved=$true}
    responsive=[ordered]@{contexts=5;context='Frozen when the person replies';completedIncomingChecksWrittenReply=$true;earlyWrittenCarrySavesOneBaseBreath=$true;highLoadPressurePreserved=$true;finalConfirmationNotDiscounted=$true;partialRepliesDoNotRewriteAfterLaterDelivery=$true;receivedSideReopensReadOnly=$true;nextActions='Hear reply, return task, ask own confirmation or close';actionProofCancellationAndStaleChecks=$true}
    deck=[ordered]@{candidateCards=9;equippedCards=5;scenes=3;usesPerScene=1;maximumSwapsBetweenScenes=1;randomDraw=$false;newCurrencies=0;newMetaSystems=0}
    scene=[ordered]@{workBays=2;receivedPiecesMatchModel=$true;writtenReplyRequiresActualCompleteTurn=$true;taskBandsMatchLiveAssignment=$true;borrowedChairRequiresActualDeskEvent=$true;deskEndingUsesActualLocation=$true;telephoneFollowsDirectInvite=$true;quietViewChangesNoSaveFields=$true;readableDeskInventory=$true;realControllerCollisionAndRayChecks=$true;continueReconstructsPhysicalState=$true;additionalCurrencies=0;changedRules=0;saveVersion=5}
    visual=[ordered]@{newBitmapAssets=0;existingImages=4;reviewScreenshots=7;changed='Two furnished work bays; physical received pages, reverse replies, task bands, pencil corrections, dated original and contact sheets; borrowed chair, cleared desk and final printout; moving telephone receiver and connected cord; quiet world HUD and readonly desk inventory';referenceCollectionDistributed=$false}
    scope='Eleven V13 native scenarios cover room tours, real collision and interaction rays, paper/desk/contact-phone/pencil branches, partial incoming words, active task assignment, real title Continue, 4:3, 1080p and missing art. Five selected regressions exercise V12 reverse speaker order, V11, V10, V8 and older save continuation. Desk reading, translation and view toggles are checked against the entire save JSON. Completed strips are scanned in both languages while virtualized. The existing rules are unchanged; model and text certificates are rerun. Counts include repeated state assertions, not independent human observations or fun ratings. V10 balance search remains historical evidence. No fresh Unity BuildPipeline build, clean-machine test, human blind test or Steam submission.'
}
$summaryPath=Join-Path $projectRoot 'Documentation/QA-results.json'
$summary | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $summaryPath -Encoding UTF8
$gallery=Join-Path $projectRoot 'Documentation/Preview'
New-Item -ItemType Directory -Force -Path $gallery | Out-Null
$shots=[ordered]@{
    'Room-v13'='v13-office-tour-cn/62-room--1.png'
    'FangDesk-v13'='v13-office-paper-cn/60-desk-0-1.png'
    'WorkBay-v13'='v13-office-room-en/60-desk-1-1.png'
    'WorkBayBefore-v13'='v13-office-tour-cn/60-desk-1-tour.png'
    'PartialDesk-v13'='v13-office-partial-en/61-desk-read-1-partial-0.png'
    'Telephone-v13'='v13-office-task-cn/60-desk-0-2.png'
    'DeskEnding-v13'='v13-office-room-en/51-reply-ending.png'

}
foreach($shot in $shots.GetEnumerator()){
    $from=Join-Path $preview ('QA/'+$shot.Value)
    Copy-Item -LiteralPath $from -Destination (Join-Path $gallery ($shot.Key+'.png')) -Force
}
$documents=[ordered]@{
    'Documentation/README_DEMO-v13.txt'='README_DEMO.txt'
    'Documentation/Design-Iteration-v13.txt'='DesignNotes.txt'
    'Documentation/Story-Route-Map-v11.txt'='StoryRouteMap.txt'
    'Documentation/Playtest-v13.txt'='PlaytestGuide.txt'
    'Documentation/QA-results.json'='Verification.json'
    'Documentation/Model-witnesses.txt'='ModelVerification.txt'
    'Documentation/Story-text-verification.txt'='StoryTextVerification.txt'
    'Documentation/Scene-captures-v13.json'='SceneCaptureVerification.json'
    'Documentation/SceneReview-v13.html'='SceneReview.html'
    'Tools/Scene-v13-Matrix.psd1'='VerificationMatrix.psd1'
    'Assets/Resources/Audio/README_FREESOUND_LIST.md'='AudioCredits.txt'
    'Assets/Resources/Design/Display-LICENSE.txt'='FontLicense.txt'
}
foreach($document in $documents.GetEnumerator()){Copy-Item -LiteralPath (Join-Path $projectRoot $document.Key) -Destination (Join-Path $preview $document.Value) -Force}
$previewGallery=Join-Path $preview 'Preview'
New-Item -ItemType Directory -Force -Path $previewGallery | Out-Null
foreach($shot in $shots.Keys){Copy-Item -LiteralPath (Join-Path $gallery ($shot+'.png')) -Destination (Join-Path $previewGallery ($shot+'.png')) -Force}
$launcher='@echo off'+"`r`n"+'start "The Third Door" "%~dp0TheThirdDoor.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900'+"`r`n"
[IO.File]::WriteAllText((Join-Path $preview 'PlayDemo.cmd'),$launcher,[Text.Encoding]::ASCII)
$expected=@{'TheThirdDoor_Data/Managed/Assembly-CSharp.dll'=$hash;'Verification.json'=(Get-FileHash -LiteralPath $summaryPath -Algorithm SHA256).Hash}
foreach($name in @('SceneReview.html','SceneCaptureVerification.json')){$expected[$name]=(Get-FileHash -LiteralPath (Join-Path $preview $name) -Algorithm SHA256).Hash}
foreach($shot in $shots.Keys){$path='Preview/'+$shot+'.png';$expected[$path]=(Get-FileHash -LiteralPath (Join-Path $preview $path) -Algorithm SHA256).Hash}
foreach($art in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Design/Illustrations') -Filter *.png){
    $artHash=(Get-FileHash -LiteralPath $art.FullName -Algorithm SHA256).Hash
    if((Get-FileHash -LiteralPath (Join-Path $preview ('Art/'+$art.Name)) -Algorithm SHA256).Hash -ne $artHash){throw ('Stale art '+$art.Name)}
    $expected['Art/'+$art.Name]=$artHash
}
$archivePath=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v13_Preview.zip'
$temporary=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v13_Preview.partial.zip'
$files=Get-ChildItem -LiteralPath $preview | Where-Object {$_.Name -ne 'QA' -and $_.Name -notlike '*DoNotShip*'} | ForEach-Object {$_.FullName}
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
    foreach($name in @('PlayDemo.cmd','TheThirdDoor.exe','README_DEMO.txt','StoryRouteMap.txt','PlaytestGuide.txt','SceneReview.html','SceneCaptureVerification.json')){if(!($zip.Entries | Where-Object {$_.FullName -eq $name})){throw ('Missing launch/document file '+$name)}}
}finally{$zip.Dispose()}
$buildRoot=[IO.Path]::GetFullPath((Join-Path $projectRoot 'Builds'))+[IO.Path]::DirectorySeparatorChar
foreach($target in @($temporary,$archivePath)){if(![IO.Path]::GetFullPath($target).StartsWith($buildRoot,[StringComparison]::OrdinalIgnoreCase)){throw 'Archive path escaped Builds.'}}
Move-Item -LiteralPath $temporary -Destination $archivePath -Force
$packageHash=(Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash
($packageHash+'  '+[IO.Path]::GetFileName($archivePath)) | Set-Content -LiteralPath ($archivePath+'.sha256') -Encoding UTF8
$manifest=[ordered]@{version='13.0';sourceBaseCommit='bbdc11cfb566bd96501984ca8205b77897a3ed1c';sourceBranch='codex/lived-office-v13';archive=[IO.Path]::GetFileName($archivePath);sha256=$packageHash;assemblySHA256=$hash;bytes=(Get-Item -LiteralPath $archivePath).Length;zipEntryChecksumsVerified=$true;verifiedEntries=$expected.Count;nativePassed=$nativeTotal;modelPassed=$summary.model.passed;extractedSmokeTest='Pending';previousV12ArchivePreserved=$true}
$manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $projectRoot 'Documentation/Package-v13.json') -Encoding UTF8
Write-Output ('PACKAGED / '+$archivePath)
Write-Output ('MODEL / '+$summary.model.passed+'; NATIVE / '+$nativeTotal+'; CASES / '+$cases.Count)
Write-Output ('ASSEMBLY SHA256 / '+$hash)
Write-Output ('PACKAGE SHA256 / '+$packageHash)
