$ErrorActionPreference = "Stop"

$Root = "F:\Jarvis-Free-Native"
$SofieScript = Join-Path $Root "voice\InvokeSofieTts.ps1"
$WhisperScript = Join-Path $Root "voice\InvokeWhisperStt.ps1"
$AllTestsScript = Join-Path $Root "voice\tests\RunAllVoiceTests.ps1"
$WhisperStream = Join-Path $Root "voice\providers\whisper.cpp\runtime\Release\whisper-stream.exe"
$WhisperModel = Join-Path $Root "voice\providers\whisper.cpp\models\ggml-base.bin"
$ManualSpeechDir = Join-Path $Root "output\speech\manual"
$ManualTranscriptDir = Join-Path $Root "output\transcripts\manual"

New-Item -ItemType Directory -Force -Path $ManualSpeechDir | Out-Null
New-Item -ItemType Directory -Force -Path $ManualTranscriptDir | Out-Null

function Show-Menu {
    Clear-Host
    Write-Host "Jarvis Voice Manual Test"
    Write-Host ""
    Write-Host "Default TTS: Sofie (sv-SE-SofieNeural via edge-tts)"
    Write-Host "Default STT: Whisper.cpp base, Swedish"
    Write-Host ""
    Write-Host "1. Test Sofie TTS"
    Write-Host "2. Transcribe audio file with Whisper STT"
    Write-Host "3. Live microphone STT stream"
    Write-Host "4. Run automated voice tests"
    Write-Host "5. Open output folders"
    Write-Host "Q. Quit"
    Write-Host ""
}

function Test-SofieTtsManual {
    $text = Read-Host "Text for Sofie"
    if ([string]::IsNullOrWhiteSpace($text)) {
        $text = "Hej, jag heter Jarvis. Sofie ar redo."
    }

    $safeName = "sofie-manual-" + (Get-Date -Format "yyyyMMdd-HHmmss") + ".mp3"
    $out = Join-Path $ManualSpeechDir $safeName
    & $SofieScript -Text $text -Out $out | Format-List
    Start-Process -FilePath $out
    Write-Host ""
    Write-Host "Saved and opened: $out"
}

function Test-WhisperFileManual {
    $path = Read-Host "Audio file path (mp3/wav)"
    if ([string]::IsNullOrWhiteSpace($path)) {
        Write-Host "No file path entered."
        return
    }

    $out = Join-Path $ManualTranscriptDir (([System.IO.Path]::GetFileNameWithoutExtension($path)) + "-transcript.txt")
    & $WhisperScript -Input $path -Out $out -Language sv -Model base | Format-List
    Write-Host ""
    Write-Host "Transcript saved: $out"
}

function Start-LiveMicStt {
    if (-not (Test-Path -LiteralPath $WhisperStream)) {
        throw "Missing whisper-stream.exe: $WhisperStream"
    }
    if (-not (Test-Path -LiteralPath $WhisperModel)) {
        throw "Missing Whisper model: $WhisperModel"
    }

    $out = Join-Path $ManualTranscriptDir ("live-mic-" + (Get-Date -Format "yyyyMMdd-HHmmss") + ".txt")
    Write-Host ""
    Write-Host "Starting live STT. Speak Swedish. Press Ctrl+C to stop."
    Write-Host "Transcript file: $out"
    Write-Host ""
    & $WhisperStream -m $WhisperModel -l sv --step 2000 --length 6000 --keep 400 -f $out
}

while ($true) {
    Show-Menu
    $choice = Read-Host "Choose"

    try {
        switch ($choice.ToUpperInvariant()) {
            "1" { Test-SofieTtsManual }
            "2" { Test-WhisperFileManual }
            "3" { Start-LiveMicStt }
            "4" { & $AllTestsScript }
            "5" {
                Start-Process -FilePath $ManualSpeechDir
                Start-Process -FilePath $ManualTranscriptDir
            }
            "Q" { break }
            default { Write-Host "Unknown choice." }
        }
    }
    catch {
        Write-Host ""
        Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
    }

    Write-Host ""
    Read-Host "Press Enter to continue"
}
