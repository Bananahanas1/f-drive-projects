$ErrorActionPreference = "Stop"

$tests = @(
    "F:\Jarvis-Free-Native\voice\tests\Test-SofieTts.ps1",
    "F:\Jarvis-Free-Native\voice\tests\Test-WhisperStt.ps1",
    "F:\Jarvis-Free-Native\voice\tests\Test-VoiceRoundtrip.ps1"
)

$failed = @()

foreach ($test in $tests) {
    Write-Host ""
    Write-Host "== Running $test =="
    powershell -ExecutionPolicy Bypass -File $test
    if ($LASTEXITCODE -ne 0) {
        $failed += $test
    }
}

if ($failed.Count -gt 0) {
    Write-Host ""
    Write-Host "VOICE TESTS FAILED"
    $failed | ForEach-Object { Write-Host " - $_" }
    exit 1
}

Write-Host ""
Write-Host "VOICE TESTS PASSED"
exit 0
