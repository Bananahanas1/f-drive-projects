# Jarvis Free Native

Separat, saker .NET/voice-prototyp utanfor `F:\Jarvis-clean`.

Den har mappen ska inte andra Jarvis-clean och ska inte rora `F:\New project`.

## Kor appen

```powershell
cd F:\Jarvis-Free-Native
dotnet run --project src\JarvisFreeNative\JarvisFreeNative.csproj
```

## Ren Voice Pipeline

Voice-labbet ar borttaget. Kvar ar bara testbar TTS/STT som kan portas till Jarvis senare.

Default:

- TTS: `sv-SE-SofieNeural` via `edge-tts`
- TTS kostnad: ingen API key, men online/cloud
- STT: `whisper.cpp`
- STT modell: `ggml-base.bin`
- STT kostnad: lokal/offline, ingen API key

Provider scripts:

```powershell
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\InvokeSofieTts.ps1 -Text "Hej fran Sofie" -Out F:\Jarvis-Free-Native\output\speech\sofie-test.mp3
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\InvokeWhisperStt.ps1 -Input F:\Jarvis-Free-Native\output\speech\sofie-test.mp3
```

Voice tests:

```powershell
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\tests\RunAllVoiceTests.ps1
powershell -ExecutionPolicy Bypass -File F:\Jarvis-Free-Native\voice\tests\StartManualVoiceTest.ps1
```

## Testa core

```powershell
dotnet build F:\Jarvis-Free-Native\JarvisFreeNative.slnx
dotnet run --project F:\Jarvis-Free-Native\tests\JarvisFreeNative.Tests\JarvisFreeNative.Tests.csproj
```

## Viktig sakerhet

- Default workspace ar `F:\Jarvis-Free-Native\workspace`.
- Fulla paths blockas i filkommandon.
- `..` path traversal blockas.
- Terminal kor bara i workspace.
- Terminal tillater bara `dotnet build`, `dotnet test`, `git status`, `ollama list`, `get current state`.
- `F:\Jarvis-clean` andras inte av denna prototyp.
- `F:\New project` andras inte av denna prototyp.

## Nasta AI

Las forst:

- `docs\FREE_JARVIS_STATIC_ANALYSIS.md`
- `docs\CLEAN_JARVIS_COMPATIBILITY.md`
- `docs\INTEGRATION_HANDOFF.md`
- `docs\VOICE_PIPELINE_HANDOFF.md`
- `TODO_NEXT.md`
