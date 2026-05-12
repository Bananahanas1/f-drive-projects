# FREE_JARVIS_STATIC_ANALYSIS.md

## Slutsats

`F:\Free Jarvis` verkar vara en paketerad Python desktop-assistent med namnet `ProjectPixel`.

Det finns byggspår i `_internal`, men ingen läsbar appkälla. Därför ska Free Jarvis behandlas som inspiration, inte som kodkälla.

## Exakta observationer

- Huvud-exe: `F:\Free Jarvis\ProjectPixel.exe`
- SHA256: `C5707B2F5A439A08A624B63A32034EF54A3710FD749A0D8081E670CAB4170555`
- Signatur: unsigned / `NotSigned`
- Toppnivå:
  - `.env`
  - `.tts_cache`
  - `ProjectPixel.exe`
  - `_internal`

## `_internal` säger detta

Det ser ut som en Python 3.11 one-folder bundle:

- `python311.dll`
- `python3.dll`
- `base_library.zip`
- många `.pyd` extension modules
- många `*.dist-info` mappar med dependency metadata

Viktiga dependency-spår:

- GUI: `_tkinter.pyd`, `_tcl_data`, `_tk_data`, `tcl86t.dll`, `tk86t.dll`
- speech input/audio: `speech_recognition`, `pyaudio`, `pocketsphinx`, `_sounddevice_data`
- TTS/API: Google discovery JSON för `speech` och `texttospeech`
- network/API: `aiohttp`, `httplib2`, `googleapiclient`, `tornado`, `gevent`
- crypto: `cryptography`, `Crypto`, `bcrypt`, OpenSSL DLLs
- storage: `_sqlite3.pyd`, `sqlite3.dll`
- general data/UI: `numpy`, `matplotlib`, `PIL`, `IPython`, `jedi`, `nbformat`

`.env` innehåller dessa variabelnamn:

- `GROQ_API_KEY`
- `OPENWEATHER_API_KEY`
- `CITY`

Värdena kopierades inte och ska aldrig in i chat, docs, logs eller minne.

`.tts_cache`:

- 41 `.mp3`-filer
- cirka 1.8 MB totalt
- hash-liknande filnamn

## Vad som inte gick att få fram säkert

Jag hittade inga app-specifika läsbara källfiler som:

- `main.py`
- `jarvis.py`
- `ProjectPixel.py`
- `assistant.py`
- app-specifik JSON/YAML/TOML config

De enda `.py`-filerna jag hittade var IPython dependency-filer. Appens egen logik ligger sannolikt packad i exe/bytecode.

## Säkert beslut

Vi bygger en egen variant med samma huvudidéer:

- conversational assistant
- optional voice layer
- TTS cache
- weather/API provider
- local command execution

Men allt görs Jarvis-native:

- `CommandRouter` före LLM
- `CommandValidator`
- `PendingApproval`
- whitelistad terminal
- workspace-låsta filverktyg
- inga kopierade secrets
- ingen kopierad oklar appkod
