# TODO_NEXT.md

Senast uppdaterad: 2026-05-10

## Klart i denna prototyp

- [x] Skapad separat mapp: `F:\Jarvis-Free-Native`
- [x] .NET 8 console app + enkel testharness
- [x] Safe local command router fore LLM
- [x] Pending approval for fil-create/write/append
- [x] Pending approval for terminal preview/run
- [x] Pending approval for memory save
- [x] Path traversal block
- [x] Terminal whitelist
- [x] Ollama chat provider + lokal fallback
- [x] Handoff-docs for integration med Jarvis-clean
- [x] Sofie satt som default TTS: `sv-SE-SofieNeural`
- [x] Whisper.cpp satt som default STT med `ggml-base.bin`
- [x] Voice-labbet borttaget
- [x] Rena provider scripts skapade:
  - `voice\InvokeSofieTts.ps1`
  - `voice\InvokeWhisperStt.ps1`
  - `voice\NormalizeVoiceTranscript.ps1`
- [x] Rena voice tests skapade:
  - `voice\tests\Test-SofieTts.ps1`
  - `voice\tests\Test-WhisperStt.ps1`
  - `voice\tests\Test-VoiceRoundtrip.ps1`
  - `voice\tests\RunAllVoiceTests.ps1`
  - `voice\tests\StartManualVoiceTest.ps1`

## Nasta steg

- [ ] Porta inte till `F:\Jarvis-clean` innan anvandaren uttryckligen ber om integration.
- [ ] Nar integration startar: skapa `ITtsProvider` och `ISttProvider` i Jarvis-clean med tester forst.
- [ ] STT-transkript ska skickas till `CommandRouterV1`.
- [ ] TTS far lasa svar hogt, men aldrig secrets/pending previews.
- [ ] Audio/transcript cache ska ligga i kontrollerad Jarvis-mapp, inte fritt pa F-disken.

## Inte nu

- [ ] Korr inte `F:\Free Jarvis\ProjectPixel.exe` som admin.
- [ ] Dekompilera inte ProjectPixel utan tydligt godkannande/licenslage.
- [ ] Kopiera inte dependency bundle fran Free Jarvis.
- [ ] Ge inte appen fri skrivaccess till F-disken.
