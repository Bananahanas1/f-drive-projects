# VOICE_PIPELINE_HANDOFF.md

Senast uppdaterad: 2026-05-10

Voice-labbet ar borttaget. Kvar ar en ren testbar voice pipeline for senare Jarvis-clean integration.

## Default pipeline

- TTS: `sv-SE-SofieNeural` via `edge-tts`
- TTS key: ingen API key
- TTS note: online/cloud, inte lokal
- STT: `whisper.cpp`
- STT model: `ggml-base.bin`
- STT key: ingen API key
- STT note: lokal/offline

## Runtime paths

- TTS script: `F:\Jarvis-Free-Native\voice\InvokeSofieTts.ps1`
- STT script: `F:\Jarvis-Free-Native\voice\InvokeWhisperStt.ps1`
- Transcript normalizer: `F:\Jarvis-Free-Native\voice\NormalizeVoiceTranscript.ps1`
- All tests: `F:\Jarvis-Free-Native\voice\tests\RunAllVoiceTests.ps1`
- Manual test console: `F:\Jarvis-Free-Native\voice\tests\StartManualVoiceTest.ps1`
- TTS config: `F:\Jarvis-Free-Native\voice\providers\default-tts-voice.json`
- STT config: `F:\Jarvis-Free-Native\voice\providers\default-stt-provider.json`
- Pipeline config: `F:\Jarvis-Free-Native\voice\providers\default-voice-pipeline.json`

## Integration rule for Jarvis-clean

When this is ported into Jarvis-clean:

1. STT transcript must be normalized, then passed to `CommandRouterV1`.
2. TTS may read approved Jarvis responses out loud.
3. TTS must not read secrets, API keys, or hidden pending previews.
4. Audio and transcript files must stay inside a controlled Jarvis cache folder.
5. File writes and terminal actions still require Jarvis pending approval.

Do not copy the old browser lab or SAPI lab into Jarvis-clean.
