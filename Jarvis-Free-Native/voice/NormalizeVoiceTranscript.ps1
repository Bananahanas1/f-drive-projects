param(
    [Parameter(Mandatory = $true)]
    [string]$Text
)

$normalized = $Text.ToLowerInvariant()

# Whisper can spell names phonetically with Swedish vowels or mojibake.
$normalized = [regex]::Replace($normalized, "j.{0,4}rvis", "jarvis")

$replacements = [ordered]@{
    "jaervis" = "jarvis"
    "jervis" = "jarvis"
    "jarviss" = "jarvis"
    "sophie" = "sofie"
    "sofia" = "sofie"
    "stottus" = "status"
    "statis" = "status"
    "statys" = "status"
    "standard rost" = "standardrost"
}

foreach ($key in $replacements.Keys) {
    $normalized = $normalized.Replace($key, $replacements[$key])
}

$normalized = [regex]::Replace($normalized, "[^\p{L}\p{N}/ ]+", " ")
$normalized = [regex]::Replace($normalized, "\s+", " ").Trim()

$normalized
