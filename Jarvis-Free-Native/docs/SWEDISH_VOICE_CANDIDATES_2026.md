# SWEDISH_VOICE_CANDIDATES_2026.md

Senast uppdaterad: 2026-05-10

Projektets valda default ar nu:

- `sv-SE-SofieNeural`
- Provider: `edge-tts`
- Typ: svensk kvinnlig TTS
- API key: nej
- Kostnad: ingen API key, men online/cloud service

## Kvar som fallback

| Provider | Voice/model | Kommentar |
| --- | --- | --- |
| Piper local | `sv_SE-alma-medium` | Lokal kvinnlig svensk fallback |
| Piper local | `sv_SE-lisa-medium` | Lokal svensk fallback |
| Piper local | `sv_SE-nst-medium` | Lokal svensk fallback |
| Microsoft Edge online | `sv-SE-MattiasNeural` | Gratis online mansrost via `edge-tts` |

## Inte i aktiv pipeline

- Google Cloud
- Azure official API
- ElevenLabs
- OpenAI

Anledning: de kan kosta pengar nar credits/free quota tar slut.

## Testa nuvarande val

```powershell
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\tests\RunAllVoiceTests.ps1
```
