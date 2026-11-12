param()
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$previous=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v21_Preview.zip'
if((Get-FileHash -LiteralPath $previous -Algorithm SHA256).Hash -ne 'D8C92D0E2F2439C0B386B3BCF5C5B9FB208F2414E1BACFE272A42D2E2828A4B4'){throw 'The V21 archive changed.'}
$preview=Join-Path $projectRoot 'Builds/Constructivist-v22'
$assembly=Get-Item -LiteralPath (Join-Path $preview 'TheThirdDoor_Data/Managed/Assembly-CSharp.dll')
$sources=Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets') -Recurse -Filter *.cs
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $assembly.LastWriteTimeUtc}){throw 'Source is newer than the preview assembly.'}
$editor=Get-Item -LiteralPath (Join-Path $PSScriptRoot '.build/EditorCheck.dll')
if($sources | Where-Object {$_.LastWriteTimeUtc -gt $editor.LastWriteTimeUtc}){throw 'Editor compilation is stale.'}
$hash=(Get-FileHash -LiteralPath $assembly.FullName -Algorithm SHA256).Hash
$capturePath=Join-Path $projectRoot 'Documentation/Scene-captures-v22.json'
$captures=Get-Content -LiteralPath $capturePath -Raw | ConvertFrom-Json
if($captures.status -ne 'Passed' -or $captures.assemblySHA256 -ne $hash -or $captures.captures.Count -ne 10 -or $captures.audio.Count -ne 3){throw 'Current scene picture/audio review missing.'}
$matrix=Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Scene-v22-Matrix.psd1')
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
    version='22.0';date=[DateTime]::UtcNow.ToString('o');engine='2022.3.62f3'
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
    visual=[ordered]@{newBitmapAssets=0;existingImages=4;reviewScreenshots=10;changed='Independent own-answer leaf after actual personal consent; direct, separate and handoff confirmation provenance; Fang stamp and Chuan leaf gesture; own-answer reading beside preserved earlier reply; unsigned closing keeps a blank mark';referenceCollectionDistributed=$false}
    reactions=[ordered]@{kinds=9;maximumDurationSeconds=.85;onlyWhenDeskVisible=$true;coalescedBehindUI=$true;pauseFreezesMotion=$true;continueDoesNotReplay=$true;readDoesNotReplay=$true;actualReceivedWordsOnly=$true;stampedReplyContextPreserved=$true;proceduralClips=3;foleyHasSpatialAttenuation=$true;newRules=0}
    modelCertificate='Retained V13 certificate; model and narrative rule sources are unchanged in V14 through V22; new contextual remarks, own-answer provenance and reading, reply dockets, working poses and HUD coexistence are checked natively'
    aftermath=[ordered]@{publicNoticeVariants=6;publicSheetIsNotReceipt=$true;contactNeedsDeliveredNameOrOwnPublishedCopy=$true;oldEditionReversePersists=$true;doorHintsUseActualPriorityAndBasicWindow=$true;doorConfirmationRequiresOwnAnswer=$true;hybridStrategyKeepsActualMeetingPlace=$true;restingPenUsesActualTwoItemWindow=$true;noticeReadingIsReadOnly=$true;newRules=0}
    recipientView=[ordered]@{rejectedAttemptsLeaveQuestions=$true;rejectedPaperMotion=$true;queuedOldQuestionDropsAfterActualCorrection=$true;sourceCheckDoesNotPretendRecipientHeard=$true;missingBoxesNeedActualDelivery=$true;memoryUsesActualStampedReply=$true;memoryPersistsAcrossScenes=$true;taskQuestionKeepsActualOwner=$true;newResources=0;newSaveFields=0}
    closing=[ordered]@{actualEndingsCovered=2;retainedV17ActualEndingsCovered=7;marksNeedOwnActualConsent=$true;receivedIsNotSigned=$true;earlyDepartureKeepsMissingFields=$true;closedTripsRemoveLivePrompts=$true;closingClearsPendingAndActiveGestures=$true;successfulCorrectionCancelsActiveRejection=$true;penCaseUsesActualClosing=$true;unfinishedRestEnvelopeNeedsRealExhaustion=$true;nextCopyUsesActualCoordinatorEnding=$true;newSaveFields=0;newRules=0}
    draft=[ordered]@{separateEnvelopes=$true;temporarySessionOnly=$true;maximumUndo=8;swap=$true;thirdPieceDoesNotReplace=$true;inspectionDoesNotSelect=$true;disabledCardsExplain=$true;spentSharedCardRemainsUnavailable=$true;proofCancellationPreserves=$true;actualSpeechClearsUndo=$true;restoredRunClearsDraft=$true;knownCapacityCostOnly=$true;futureReceptionHidden=$true;newSaveFields=0;newRules=0}
    paperTraces=[ordered]@{oneOriginalNeedsActualCheckedDelivery=$true;splitClipsNeedSeparateActualArrivals=$true;openCornerUsesLiveProgress=$true;ownerTabNeedsActualHandoff=$true;hybridTracesCoexist=$true;previousTripUsesFrozenEnvelope=$true;oldCopyCannotCompleteCurrentReceipt=$true;restoredObjectsDoNotReplay=$true;newSaveFields=0;newRules=0}
    asides=[ordered]@{kinds=14;voices=2;languages=2;durationSeconds=5.5;trigger='Actual visible desk gesture';noInputCapture=$true;pauseAndReadingFreezeTime=$true;turningAwayHides=$true;newRecipientEventClearsOldLine=$true;phaseEndingAndRestoreClear=$true;readDoesNotReplay=$true;sourceCheckCannotPretendRecipientHeard=$true;typesettingCatalogueIsNotStoryEvidence=$true}
    contextualReactions=[ordered]@{capture='Incoming envelope stamp, actual received bits, this recipient previous paper and the speaker frozen reply context';immutableAfterGesture=$true;languageKeepsContext=$true;priorMethodUsesActualArrivals=$true;presetNamesIgnored=$true;realMidRunSwitches=1;deskLocationPersists=$true;storyStamps=11;renderingCatalogueCases=716;catalogueIsNotPlotEvidence=$true}
    workingPoses=[ordered]@{cupNeedsFullUnassignedIncoming=$true;cupClearsPaperAndFitsRealTabletop=$true;lampUsesActualPartialOrAssignedPaper=$true;visibleGestureDrivesMotion=$true;pauseFreezes=$true;restoreAndPhaseSnapWithoutReplay=$true;readerUsesActualCupPose=$true;noExtraLights=$true;newSaveFields=0;newRules=0}
    hud=[ordered]@{readableCharacterWordsSuppressResourceReadout=$true;inputNotCaptured=$true;expandedViewPreservesEntireRun=$true}
    replyAfterimages=[ordered]@{requiresActualHeardReply=$true;frozenPublicWordsOnly=$true;laterSupplementSeparate=$true;pencilledQuestionIsNotHeardItems=$true;questionGlyphHasReadableWorldSize=$true;laterLeafClearsActualTabletop=$true;readerFlipUsesActualButton=$true;translationKeepsSide=$true;pauseBlocksHiddenFlip=$true;readingIsReadOnly=$true;lateSupplementCannotConfirm=$true;actualFinalReconfirmation=$true;continueRebuildsWithoutReplay=$true;newRules=0;newSaveFields=0}
    ownAnswers=[ordered]@{requiresActualConsent=$true;proofFromConversationOrCorrespondence=$true;handoffTargetsRecipient=$true;actualProvenanceMethods=3;waitingIsUnsigned=$true;firstSpeakerNeedsNoEarlierReplyBoard=$true;earlierReplyPreserved=$true;readOnlyOwnPage=$true;translationKeepsPage=$true;pauseBlocksHiddenButton=$true;returnsToEarlierSelectedSide=$true;visibleGestureOnly=$true;continuedOwnAnswerNeedsNoReplay=$true;closedBlankPageHasNoLivePrompt=$true;newRules=0;newSaveFields=0;compatibilityRemarkSamplesAreNotPlotEvidence=$true}
    scope='Seven V22 scenarios cover direct own answers, separate confirmation after an early reply, the reverse direction at 4:3, actual combined handoff and own-part question, one real between-scene swap, coordinator closing at 1080p, real Continue after one final answer, and room tour. Three regressions cover local drafts, family dispatch and an old save. Current own-page ink is compared with the real per-person consent flag and an actual conversation or correspondence witness. Real buttons open the separate own-answer page and return to the selected incoming or earlier-reply side. Complete-save invariance, translation, pause and restored suppression are checked. The Continue reader uses the real desk station and own-answer button after actual title Continue; its entry camera is not used as a claim of a new walk. The retained 676-sample catalogue plus 40 own-answer samples are rendering checks; restored/withdrawn compatibility wording is not claimed as a newly reached plot route. Core model and authored-story certificates remain from V13. Counts include repeated assertions. No human blind test, fresh Unity BuildPipeline build, clean-machine check or Steam submission.'
}
$summaryPath=Join-Path $projectRoot 'Documentation/QA-results.json'
$summary | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $summaryPath -Encoding UTF8
$gallery=Join-Path $projectRoot 'Documentation/Preview'
New-Item -ItemType Directory -Force -Path $gallery | Out-Null
$shots=[ordered]@{
    'Waiting-v22'='v22-office-partial-early-final-en/60-desk-1-after-supplement.png'
    'ChuanOwn-v22'='v22-office-partial-early-final-en/60-desk-1-confirmed-2.png'
    'ChuanAnswer-v22'='v22-office-partial-early-final-en/90-own-answer-1-confirmed-2.png'
    'FangOwn-v22'='v22-office-partial-early-final-en/70-desk-motion-0-confirmed-2.png'
    'FangAnswer-v22'='v22-office-partial-early-final-en/90-own-answer-0-confirmed-2.png'
    'Spoken-v22'='v22-office-room-quote-cn/60-desk-1-spoken-2.png'
    'Handoff-v22'='v22-office-task-handoff-own-en/90-own-answer-1-handoff-own.png'
    'Reverse-v22'='v22-office-partial-reverse-early-final-cn/90-own-answer-0-confirmed-2.png'
    'Continue-v22'='v22-office-partial-early-final-own-continue-en/93-own-continued.png'
    'Unsigned-v22'='v22-office-ending-loop-en/60-desk-0-3.png'
}
foreach($shot in $shots.GetEnumerator()){
    $from=Join-Path $preview ('QA/'+$shot.Value)
    Copy-Item -LiteralPath $from -Destination (Join-Path $gallery ($shot.Key+'.png')) -Force
}
$documents=[ordered]@{
    'Documentation/README_DEMO-v22.txt'='README_DEMO.txt'
    'Documentation/Design-Iteration-v22.txt'='DesignNotes.txt'
    'Documentation/Story-Route-Map-v11.txt'='StoryRouteMap.txt'
    'Documentation/Playtest-v22.txt'='PlaytestGuide.txt'
    'Documentation/QA-results.json'='Verification.json'
    'Documentation/Model-witnesses.txt'='ModelVerification.txt'
    'Documentation/Story-text-verification.txt'='StoryTextVerification.txt'
    'Documentation/Scene-captures-v22.json'='SceneCaptureVerification.json'
    'Documentation/SceneReview-v22.html'='SceneReview.html'
    'Tools/Scene-v22-Matrix.psd1'='VerificationMatrix.psd1'
    'Assets/Resources/Audio/README_FREESOUND_LIST.md'='AudioCredits.txt'
    'Assets/Resources/Design/Display-LICENSE.txt'='FontLicense.txt'
}
foreach($document in $documents.GetEnumerator()){Copy-Item -LiteralPath (Join-Path $projectRoot $document.Key) -Destination (Join-Path $preview $document.Value) -Force}
$previewGallery=Join-Path $preview 'Preview'
New-Item -ItemType Directory -Force -Path $previewGallery | Out-Null
foreach($shot in $shots.Keys){Copy-Item -LiteralPath (Join-Path $gallery ($shot+'.png')) -Destination (Join-Path $previewGallery ($shot+'.png')) -Force}
$audioGallery=Join-Path $previewGallery 'Audio-v22'
New-Item -ItemType Directory -Force -Path $audioGallery | Out-Null
foreach($name in @('desk-paper','desk-clip','desk-pencil')){
    $from=Join-Path $preview ('QA/v22-office-tour-cn/'+$name+'.wav')
    Copy-Item -LiteralPath $from -Destination (Join-Path $audioGallery ($name+'.wav')) -Force
    New-Item -ItemType Directory -Force -Path (Join-Path $gallery 'Audio-v22') | Out-Null
    Copy-Item -LiteralPath $from -Destination (Join-Path $gallery ('Audio-v22/'+$name+'.wav')) -Force
}
$launcher='@echo off'+"`r`n"+'start "The Third Door" "%~dp0TheThirdDoor.exe" -screen-fullscreen 0 -screen-width 1600 -screen-height 900'+"`r`n"
[IO.File]::WriteAllText((Join-Path $preview 'PlayDemo.cmd'),$launcher,[Text.Encoding]::ASCII)
$expected=@{'TheThirdDoor_Data/Managed/Assembly-CSharp.dll'=$hash;'Verification.json'=(Get-FileHash -LiteralPath $summaryPath -Algorithm SHA256).Hash}
foreach($name in @('SceneReview.html','SceneCaptureVerification.json')){$expected[$name]=(Get-FileHash -LiteralPath (Join-Path $preview $name) -Algorithm SHA256).Hash}
foreach($shot in $shots.Keys){$path='Preview/'+$shot+'.png';$expected[$path]=(Get-FileHash -LiteralPath (Join-Path $preview $path) -Algorithm SHA256).Hash}
foreach($name in @('desk-paper','desk-clip','desk-pencil')){$path='Preview/Audio-v22/'+$name+'.wav';$expected[$path]=(Get-FileHash -LiteralPath (Join-Path $preview $path) -Algorithm SHA256).Hash}
foreach($art in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets/Resources/Design/Illustrations') -Filter *.png){
    $artHash=(Get-FileHash -LiteralPath $art.FullName -Algorithm SHA256).Hash
    if((Get-FileHash -LiteralPath (Join-Path $preview ('Art/'+$art.Name)) -Algorithm SHA256).Hash -ne $artHash){throw ('Stale art '+$art.Name)}
    $expected['Art/'+$art.Name]=$artHash
}
$archivePath=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v22_Preview.zip'
$temporary=Join-Path $projectRoot 'Builds/TheThirdDoor_Constructivist_v22_Preview.partial.zip'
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
$manifest=[ordered]@{version='22.0';sourceBaseCommit='2eec909967cb13aed6a06c777f537b9e93702922';sourceBranch='codex/own-answers-v22';archive=[IO.Path]::GetFileName($archivePath);sha256=$packageHash;assemblySHA256=$hash;bytes=(Get-Item -LiteralPath $archivePath).Length;zipEntryChecksumsVerified=$true;verifiedEntries=$expected.Count;nativePassed=$nativeTotal;modelPassed=$summary.model.passed;extractedSmokeTest='Pending';previousV21ArchivePreserved=$true}
$manifest | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $projectRoot 'Documentation/Package-v22.json') -Encoding UTF8
Write-Output ('PACKAGED / '+$archivePath)
Write-Output ('MODEL / '+$summary.model.passed+'; NATIVE / '+$nativeTotal+'; CASES / '+$cases.Count)
Write-Output ('ASSEMBLY SHA256 / '+$hash)
Write-Output ('PACKAGE SHA256 / '+$packageHash)
