# INTEGRATION_HANDOFF.md

## Mål

Bygg senare in Free-Jarvis-liknande funktioner i `F:\Jarvis-clean` utan att skapa ett andra kontrollsystem.

## Absolut regel

Voice, TTS, weather och andra provider-tools får aldrig bypassa:

```text
CommandRouterV1 -> CommandValidatorV1 -> ToolRegistryV1 -> PendingApprovalV1
```

## Rekommenderad integrationsordning

1. Läs clean status igen:
   - `CURRENT_STATE.md`
   - `TODO_NEXT.md`
   - `docs\CODEX_HANDOFF.md`
   - `docs\SESSION_LOG.md`
   - `app\CommandRouterV1.cs`
   - `app\PendingApprovalV1.cs`
   - `dashboard\index.html`

2. Skapa först docs i clean, inte runtime:
   - `docs\VOICE_MODE_PLAN.md`
   - `docs\PROVIDER_CONFIG_PLAN.md`

3. Portera TTS-cache som liten intern service:
   - ny fil: `app\Tools\TtsCacheService.cs`
   - cache under `data\tts_cache`
   - skrivning ska antingen gå via PendingApproval eller dokumenteras som intern cache med cleanup-policy
   - lägg test som bevisar att secrets aldrig hamnar i cache

4. Lägg till router-intent:
   - `CommandIntent.TtsSayRequest`
   - slash: `/säg <text>`
   - natural: `säg: <text>`
   - UI: popup/preview innan faktisk provider-cache skrivs om teamet vill strikt approval

5. Voice input ska vara adapter, inte agent:
   - microphone/STT producerar text
   - text skickas till samma input handler som chatten
   - riskabla voice-kommandon skapar samma approval popup

6. Weather/API tools:
   - använd clean `InternetStatusToolAsync` / `OfflineSkipMessageOrEmptyAsync`
   - läs keys från env eller config med redaction
   - skriv aldrig key values till chat/log/minne

7. Tests före publish:
   - C# router tests för nya intents
   - dashboard tests för approval/hint
   - secret redaction tests
   - build 0 errors

## Kod som är mest relevant att läsa i prototypen

- `src\JarvisFreeNative\Core\CommandRouter.cs`
- `src\JarvisFreeNative\Core\CommandValidator.cs`
- `src\JarvisFreeNative\Tools\TtsCache.cs`
- `src\JarvisFreeNative\Tools\WeatherTool.cs`
- `src\JarvisFreeNative\Runtime\AssistantEngine.cs`
- `tests\JarvisFreeNative.Tests\Program.cs`

## Var försiktig med

- Portera inte `AssistantEngine` rakt av. Clean har redan `HandleMessageAsync` och WebView message flow.
- Portera inte console UI.
- Lägg inte till nya smart-open V8/V9 patchar.
- Lägg inte in Free Jarvis `.env`-värden.
- Kör inte `ProjectPixel.exe` som del av build/test.
