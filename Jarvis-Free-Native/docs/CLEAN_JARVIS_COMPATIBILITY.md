# CLEAN_JARVIS_COMPATIBILITY.md

## Nuvarande clean Jarvis som prototypen ska passa mot

Aktuell faktisk kod i `F:\Jarvis-clean`:

- `Program.cs` är main WinForms/WebView2 runtime.
- `dashboard\index.html` är 3-panel UI: Project Explorer, workspace/editor/brain/terminal, chat.
- `CommandRouterV1` fångar slash commands före Ollama.
- `CommandValidatorV1` validerar required args och approvalkrav.
- `ToolRegistryV1` dokumenterar local tools.
- `PendingApprovalV1` är single source of truth för risky actions.
- `OllamaAgentHarness` är read-only; write/run-tools är explicit blockerade.
- `ModelCatalog` hanterar lokala Ollama-profiler.
- Brain är inbäddad i main dashboard via `window.jarvisShowBrainPanelV1`.
- `/explorer` är inte längre ett separat kommando; vänster Project Explorer är explorer.

## Kompatibla prototypdelar

Följande kan senare portas in i clean Jarvis i små slices:

- `CommandIntent.TtsSayRequest` som ny intent i `CommandRouterV1`
- `TtsCache` som intern cache-service, helst under `app\Tools`
- `WeatherTool` men kopplat till clean `InternetProbe` först
- `voice: <transkript>`-idén som röst-adapter ovanpå befintlig router
- env/config-redaction-regler
- fler svenska natural-language aliases

## Saker som inte ska portas direkt

- Den separata console-loopen i `Program.cs`
- Egna `PendingApprovalStore` som ersättning för `PendingApprovalV1`
- Egna workspace-regler som ersättning för clean `TryGetSafeProjectFilePath`
- Terminal runner som ersättning för clean `TerminalPreviewTool`

Clean Jarvis har redan bättre UI, bridge, tests och approval popup. Prototypen är en idébank, inte en ny runtime att klistra in.
