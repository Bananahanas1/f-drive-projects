# IMPLEMENTATION_PLAN.md

## Goal

Build a separate Jarvis-native Free Jarvis prototype that can chat, route local commands, create pending approvals, run safe tools, and later serve as integration reference for Jarvis-clean.

## Architecture

The prototype uses a small console shell around testable services:

- `CommandRouter` parses slash/natural/voice-transcript input.
- `CommandValidator` enforces required args and approval requirements.
- `PendingApprovalStore` holds one pending item.
- `SafeWorkspace` owns all file reads/writes inside `workspace`.
- `TerminalTool` previews and runs only whitelisted commands.
- `OllamaChatProvider` handles normal chat only.
- `TtsCache` is a textstub for later real TTS provider.
- `WeatherTool` uses env config only, never copied `.env` values.

## Verification

Required before handoff:

```powershell
dotnet build F:\Jarvis-Free-Native\JarvisFreeNative.slnx
dotnet run --project F:\Jarvis-Free-Native\tests\JarvisFreeNative.Tests\JarvisFreeNative.Tests.csproj
```

Expected:

- build succeeds with 0 errors
- tests prove writes do not happen before approval
- path traversal is blocked
- terminal arbitrary command is blocked
- voice transcript goes through same router
