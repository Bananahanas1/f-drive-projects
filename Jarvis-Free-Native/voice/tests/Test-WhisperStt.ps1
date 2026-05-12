$ErrorActionPreference = "Stop"

try {
    $audio = "F:\Jarvis-Free-Native\output\speech\tests\sofie-stt-source.mp3"
    $transcript = "F:\Jarvis-Free-Native\output\transcripts\tests\sofie-stt-source.txt"
    $text = "Hej Jarvis. Sofie testar speech to text."

    & "F:\Jarvis-Free-Native\voice\InvokeSofieTts.ps1" -Text $text -Out $audio | Out-Null
    $result = & "F:\Jarvis-Free-Native\voice\InvokeWhisperStt.ps1" -Input $audio -Out $transcript -Language sv -Model base
    $normalized = & "F:\Jarvis-Free-Native\voice\NormalizeVoiceTranscript.ps1" -Text $result.Transcript

    $recognized = $normalized.ToLowerInvariant()
    if ($recognized -notmatch "jarvis") {
        throw "Transcript did not contain Jarvis. Transcript: $($result.Transcript)"
    }
    if ($recognized -notmatch "sofie|sofia") {
        throw "Transcript did not contain Sofie/Sofia. Transcript: $($result.Transcript)"
    }

    Write-Host "PASS Whisper STT"
    Write-Host "Normalized transcript: $normalized"
    $result | Format-List
    exit 0
}
catch {
    Write-Error "FAIL Whisper STT: $($_.Exception.Message)"
    exit 1
}
