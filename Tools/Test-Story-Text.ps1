param([string]$EditorRoot='E:/014_Unity/Editor/2022.3.62f3/Editor')
$ErrorActionPreference='Stop'
$projectRoot=Split-Path -Parent $PSScriptRoot
$mono=Join-Path $EditorRoot 'Data/MonoBleedingEdge/bin/mono.exe'
$csc=Join-Path $EditorRoot 'Data/MonoBleedingEdge/lib/mono/4.5/csc.exe'
$scratch=Join-Path $PSScriptRoot '.build'
New-Item -ItemType Directory -Force -Path $scratch | Out-Null
$program=Join-Path $scratch 'StoryTextProbe.exe'
$sources=@('StoryTextProbe.cs','StoryTests.cs','ResponsiveTests.cs','DispatchTests.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
$sources+=@('RelationshipRun','CorrespondenceRun','OfficeRun','RelationshipSave','DispatchRun','DispatchSave','CaseDeckRun','CaseDeckSave','StoryRun','ReplyTurnRun','StoryCaseText','ReplyTurnText') | ForEach-Object {Join-Path $projectRoot ('Assets/ThirdDoor/Scripts/'+$_+'.cs')}
& $mono $csc -nologo ('-out:'+$program) @sources
if($LASTEXITCODE -ne 0){throw 'Story text probe compilation failed.'}
& $mono $program (Join-Path $projectRoot 'Documentation/Story-text-verification.txt')
if($LASTEXITCODE -ne 0){throw 'Story text probe failed.'}
