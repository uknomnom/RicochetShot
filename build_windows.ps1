$ErrorActionPreference = 'Stop'
$project = $PSScriptRoot
$editorRoot = Join-Path $env:ProgramFiles 'Unity\Hub\Editor'
$candidates = @()
if ($env:UNITY_EDITOR_PATH -and (Test-Path -LiteralPath $env:UNITY_EDITOR_PATH)) {
    $candidates = @(Get-Item -LiteralPath $env:UNITY_EDITOR_PATH)
} elseif (Test-Path -LiteralPath $editorRoot) {
    $candidates = @(Get-ChildItem -LiteralPath $editorRoot -Directory |
        Where-Object { $_.Name -match '^6000\.(3|7)\.' } |
        Sort-Object { [version]($_.Name -replace 'f.*$', '') } -Descending |
        ForEach-Object { Join-Path $_.FullName 'Editor\Unity.exe' } |
        Where-Object { Test-Path -LiteralPath $_ } |
        ForEach-Object { Get-Item -LiteralPath $_ })
}
if ($candidates.Count -eq 0) {
    throw 'Khong tim thay Unity 6.3/6.7 LTS. Cai Unity hoac dat UNITY_EDITOR_PATH den Unity.exe.'
}
$unity = $candidates[0].FullName
$log = Join-Path $project 'build-windows.log'
Write-Host "Unity: $unity"
Write-Host 'Dong project nay trong Unity truoc khi chay lenh build.'
& $unity -batchmode -quit -projectPath $project -executeMethod RicochetShot.Editor.RicochetBuild.Windows -logFile $log
if ($LASTEXITCODE -ne 0) { throw "Build that bai. Xem $log" }
$exe = Join-Path $project 'Builds\Windows\RicochetShot.exe'
if (-not (Test-Path -LiteralPath $exe)) { throw "Chua co file exe. Xem $log" }
Write-Host "Xong: $exe"
Write-Host 'Khi nop game, nen TOAN BO thu muc Builds/Windows, bao gom exe va cac file du lieu.'
