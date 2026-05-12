param(
    [Parameter(Mandatory = $true)]
    [string]$Text,

    [string]$Out = "F:\Jarvis-Free-Native\output\speech\sofie-output.mp3"
)

$ErrorActionPreference = "Stop"

$Root = [System.IO.Path]::GetFullPath("F:\Jarvis-Free-Native")
$Python = [System.IO.Path]::GetFullPath("F:\Jarvis-Free-Native\voice\providers\edge-tts\.venv\Scripts\python.exe")
$OutFull = [System.IO.Path]::GetFullPath($Out)
$Voice = "sv-SE-SofieNeural"

if (-not $OutFull.StartsWith($Root, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "TTS output must stay inside F:\Jarvis-Free-Native"
}
if (-not (Test-Path -LiteralPath $Python)) {
    throw "Missing edge-tts Python runtime: $Python"
}

$parent = Split-Path -Parent $OutFull
if (-not (Test-Path -LiteralPath $parent)) {
    New-Item -ItemType Directory -Path $parent | Out-Null
}

& $Python -m edge_tts --voice $Voice --text $Text --write-media $OutFull
if ($LASTEXITCODE -ne 0) {
    throw "Sofie TTS failed with exit code $LASTEXITCODE"
}
if (-not (Test-Path -LiteralPath $OutFull)) {
    throw "Sofie TTS did not create output: $OutFull"
}

$file = Get-Item -LiteralPath $OutFull
[pscustomobject]@{
    Provider = "edge-tts"
    Voice = $Voice
    Online = $true
    RequiresApiKey = $false
    FullName = $file.FullName
    Length = $file.Length
    LastWriteTime = $file.LastWriteTime
}
