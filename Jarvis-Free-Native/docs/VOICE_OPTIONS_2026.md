# VOICE_OPTIONS_2026.md

Senast uppdaterad: 2026-05-10

Voice-labbet ar borttaget. Aktiva voice-delar ar nu bara provider scripts, configs och tester.

## Aktiv default

| Del | Provider | Detalj | Kostnad |
| --- | --- | --- | --- |
| TTS | `edge-tts` | `sv-SE-SofieNeural` | Ingen API key, online/cloud |
| STT | `whisper.cpp` | `ggml-base.bin`, language `sv` | Lokal/offline, ingen API key |

## Fallback-roster kvar pa disk

Piper finns kvar som lokal fallback men ar inte projektets default:

- `sv_SE-alma-medium`
- `sv_SE-lisa-medium`
- `sv_SE-nst-medium`

## Borttaget

- Browser voice lab: borttaget.
- Windows SAPI voice lab: borttaget.
- Google Cloud, Azure official API, ElevenLabs och OpenAI: inte i aktiv pipeline eftersom de kan kosta pengar.

## Testa

```powershell
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\tests\RunAllVoiceTests.ps1
```

## Kallor

- edge-tts GitHub: https://github.com/rany2/edge-tts
- whisper.cpp GitHub: https://github.com/ggml-org/whisper.cpp
- whisper.cpp models: https://huggingface.co/ggerganov/whisper.cpp
- Piper GitHub: https://github.com/rhasspy/piper
