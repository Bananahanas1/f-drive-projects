$ErrorActionPreference = "Stop"

try {
    $audio = "F:\Jarvis-Free-Native\output\speech\tests\jarvis-command-roundtrip.mp3"
    $transcript = "F:\Jarvis-Free-Native\output\transcripts\tests\jarvis-command-roundtrip.txt"
    $text = "Jarvis status."

    & "F:\Jarvis-Free-Native\voice\InvokeSofieTts.ps1" -Text $text -Out $audio | Out-Null
    $result = & "F:\Jarvis-Free-Native\voice\InvokeWhisperStt.ps1" -Input $audio -Out $transcript -Language sv -Model base
    $normalized = & "F:\Jarvis-Free-Native\voice\NormalizeVoiceTranscript.ps1" -Text $result.Transcript

    $recognized = $normalized.ToLowerInvariant()
    if ($recognized -notmatch "jarvis") {
        throw "Command transcript did not contain Jarvis. Transcript: $($result.Transcript)"
    }
    if ($recognized -notmatch "status") {
        throw "Command transcript did not contain status. Transcript: $($result.Transcript)"
    }

    Write-Host "PASS Voice roundtrip"
    Write-Host "Normalized transcript: $normalized"
    $result | Format-List
    exit 0
}
catch {
    Write-Error "FAIL Voice roundtrip: $($_.Exception.Message)"
    exit 1
}
