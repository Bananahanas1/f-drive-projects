param(
    [Parameter(Mandatory = $true)]
    [Alias("Input")]
    [string]$Audio,

    [string]$Out = "",

    [ValidateSet("sv", "en", "auto")]
    [string]$Language = "sv",

    [ValidateSet("base", "tiny")]
    [string]$Model = "base"
)

$ErrorActionPreference = "Stop"

$Root = [System.IO.Path]::GetFullPath("F:\Jarvis-Free-Native")
$WhisperExe = [System.IO.Path]::GetFullPath("F:\Jarvis-Free-Native\voice\providers\whisper.cpp\runtime\Release\whisper-cli.exe")
$ModelPath = [System.IO.Path]::GetFullPath("F:\Jarvis-Free-Native\voice\providers\whisper.cpp\models\ggml-$Model.bin")
$AudioFull = [System.IO.Path]::GetFullPath($Audio)

if (-not (Test-Path -LiteralPath $WhisperExe)) {
    throw "Missing whisper-cli.exe: $WhisperExe"
}
if (-not (Test-Path -LiteralPath $ModelPath)) {
    throw "Missing Whisper model: $ModelPath"
}
if (-not (Test-Path -LiteralPath $AudioFull)) {
    throw "Missing input audio: $AudioFull"
}

if ([string]::IsNullOrWhiteSpace($Out)) {
    $baseName = [System.IO.Path]::GetFileNameWithoutExtension($AudioFull)
    $Out = "F:\Jarvis-Free-Native\output\transcripts\$baseName.txt"
}

$OutFull = [System.IO.Path]::GetFullPath($Out)
if (-not $OutFull.StartsWith($Root, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "STT output must stay inside F:\Jarvis-Free-Native"
}

$outParent = Split-Path -Parent $OutFull
if (-not (Test-Path -LiteralPath $outParent)) {
    New-Item -ItemType Directory -Path $outParent | Out-Null
}

$outPrefix = Join-Path $outParent ([System.IO.Path]::GetFileNameWithoutExtension($OutFull))
$args = @("-m", $ModelPath, "-f", $AudioFull, "-nt", "-otxt", "-of", $outPrefix)
if ($Language -ne "auto") {
    $args += @("-l", $Language)
}

$runtimeDir = Split-Path -Parent $WhisperExe
Push-Location $runtimeDir
try {
    & $WhisperExe @args
    if ($LASTEXITCODE -ne 0) {
        throw "Whisper STT failed with exit code $LASTEXITCODE"
    }
}
finally {
    Pop-Location
}

$txtPath = "$outPrefix.txt"
if (-not (Test-Path -LiteralPath $txtPath)) {
    throw "Whisper did not create transcript: $txtPath"
}

$text = (Get-Content -LiteralPath $txtPath -Raw).Trim()
[pscustomobject]@{
    Provider = "whisper.cpp"
    Model = $Model
    Language = $Language
    Online = $false
    RequiresApiKey = $false
    Input = $AudioFull
    TranscriptPath = $txtPath
    Transcript = $text
}
