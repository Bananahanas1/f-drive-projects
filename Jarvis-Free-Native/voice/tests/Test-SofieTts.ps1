$ErrorActionPreference = "Stop"

try {
    $out = "F:\Jarvis-Free-Native\output\speech\tests\sofie-tts-test.mp3"
    $text = "Hej Jarvis. Sofie ar projektets standardrost."
    $result = & "F:\Jarvis-Free-Native\voice\InvokeSofieTts.ps1" -Text $text -Out $out

    if (-not (Test-Path -LiteralPath $out)) {
        throw "Missing TTS output: $out"
    }
    if ((Get-Item -LiteralPath $out).Length -lt 10000) {
        throw "TTS output is too small to be valid: $out"
    }

    Write-Host "PASS Sofie TTS"
    $result | Format-List
    exit 0
}
catch {
    Write-Error "FAIL Sofie TTS: $($_.Exception.Message)"
    exit 1
}
