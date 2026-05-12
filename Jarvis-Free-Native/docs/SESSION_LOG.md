# SESSION_LOG.md

## 2026-05-10 - Initial Jarvis Free Native prototype

Uppdrag: använd Free Jarvis/ProjectPixel som read-only inspiration och bygg en egen separat variant utan att ändra `F:\Jarvis-clean`.

Läst först enligt Jarvis-clean-regler:

- `F:\Jarvis-clean\CURRENT_STATE.md`
- `F:\Jarvis-clean\TODO_NEXT.md`
- `F:\Jarvis-clean\BUILD_PLAN.md`
- `F:\Jarvis-clean\docs\CODEX_HANDOFF.md`
- `F:\Jarvis-clean\docs\CODEX_START_PROMPT.md`
- `F:\Jarvis-clean\docs\SESSION_LOG.md`

Extra kod/arkitektur kartlagd:

- `CommandRouterV1.cs`
- `CommandValidatorV1.cs`
- `ToolRegistryV1.cs`
- `PendingApprovalV1.cs`
- `Program.cs`
- `Agents\OllamaAgentHarness.cs`
- `Core\ModelCatalog.cs`
- `Bridges\NeuroLinkedBridge.cs`
- `Brain\FileGraphBuilder.cs`
- `dashboard\index.html`
- tests, särskilt `embedded-brain-explorer.test.js`

Viktig observation: aktuell Jarvis-clean har Brain inbäddad i main dashboard. Separat `/explorer`-fönster är borttaget; vänster Project Explorer är nu "the explorer".

Free Jarvis statiskt analyserad utan att köra exe:

- `ProjectPixel.exe` SHA256: `C5707B2F5A439A08A624B63A32034EF54A3710FD749A0D8081E670CAB4170555`
- Signaturstatus: `NotSigned`
- `_internal` visar Python 3.11 one-folder bundle med audio/speech/API-dependencies
- `.env` nyckelnamn: `GROQ_API_KEY`, `OPENWEATHER_API_KEY`, `CITY`
- `.tts_cache`: 41 mp3-filer, cirka 1.8 MB
- ingen läsbar appkälla hittad i `_internal` utöver dependency-filer

Skapat:

- `F:\Jarvis-Free-Native\src\JarvisFreeNative`
- `F:\Jarvis-Free-Native\tests\JarvisFreeNative.Tests`
- `F:\Jarvis-Free-Native\docs`
- safe workspace: `F:\Jarvis-Free-Native\workspace`

Verifiering:

- `dotnet build F:\Jarvis-Free-Native\JarvisFreeNative.slnx` - passed, 0 errors
- `dotnet run --project F:\Jarvis-Free-Native\tests\JarvisFreeNative.Tests\JarvisFreeNative.Tests.csproj` - all tests passed

## 2026-05-10 - Clean Sofie TTS + Whisper STT pipeline

Uppdrag: ta bort voice-labbet och lamna en ren testbar TTS/STT-del som senare kan integreras i Jarvis-clean.

Andrat i `F:\Jarvis-Free-Native`:

- Tog bort browser/SAPI-labbfiler:
  - `voice\web-voice-lab.html`
  - `voice\JarvisVoiceLab.ps1`
  - `voice\Start-VoiceLab.cmd`
- Tog bort gamla helper/testfiler:
  - `voice\EdgeSwedishVoiceHelper.ps1`
  - `voice\TestPiperVoice.ps1`
  - `voice\TestProjectVoice.ps1`
- Lade till ren TTS-provider:
  - `voice\InvokeSofieTts.ps1`
- Lade till ren STT-provider:
  - `voice\InvokeWhisperStt.ps1`
- Lade till voice tests:
  - `voice\tests\RunAllVoiceTests.ps1`
  - `voice\tests\Test-SofieTts.ps1`
  - `voice\tests\Test-WhisperStt.ps1`
  - `voice\tests\Test-VoiceRoundtrip.ps1`

Provider-val:

- Default TTS: `sv-SE-SofieNeural` via `edge-tts`, ingen API key, online/cloud.
- Default STT: `whisper.cpp` med `ggml-base.bin`, lokal/offline, ingen API key.

Nya configs:

- `voice\providers\default-tts-voice.json`
- `voice\providers\default-stt-provider.json`
- `voice\providers\default-voice-pipeline.json`

Nya docs:

- `docs\VOICE_PIPELINE_HANDOFF.md`

Jarvis-clean ändrades inte.
