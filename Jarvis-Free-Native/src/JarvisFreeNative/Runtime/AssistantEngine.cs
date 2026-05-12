using JarvisFreeNative.Core;
using JarvisFreeNative.Providers;
using JarvisFreeNative.Tools;

namespace JarvisFreeNative.Runtime;

public sealed class AssistantEngine
{
    private readonly AssistantConfig _config;
    private readonly SafeWorkspace _workspace;
    private readonly TerminalTool _terminal;
    private readonly TtsCache _ttsCache;
    private readonly MemoryStore _memory;
    private readonly WeatherTool _weather;
    private readonly IChatProvider _chatProvider;
    private readonly IChatProvider _fallbackChatProvider;
    private readonly PendingApprovalStore _pending;

    public AssistantEngine(
        AssistantConfig config,
        SafeWorkspace workspace,
        TerminalTool terminal,
        TtsCache ttsCache,
        MemoryStore memory,
        WeatherTool weather,
        IChatProvider chatProvider,
        IChatProvider fallbackChatProvider,
        PendingApprovalStore pending)
    {
        _config = config;
        _workspace = workspace;
        _terminal = terminal;
        _ttsCache = ttsCache;
        _memory = memory;
        _weather = weather;
        _chatProvider = chatProvider;
        _fallbackChatProvider = fallbackChatProvider;
        _pending = pending;
    }

    public async Task<string> HandleAsync(string input, CancellationToken cancellationToken = default)
    {
        var command = CommandRouter.Parse(input);
        var errors = CommandValidator.Validate(command);
        if (!command.ShouldSendToChatProvider && errors.Count > 0)
            return string.Join(Environment.NewLine, errors.Distinct());

        switch (command.Intent)
        {
            case CommandIntent.Help:
                return BuildHelp();
            case CommandIntent.Status:
                return BuildStatus();
            case CommandIntent.Tools:
                return BuildTools();
            case CommandIntent.ModelShow:
                return "Aktiv modell: " + _config.ModelName;
            case CommandIntent.ModelSwitch:
                return SwitchModel(command.Arguments.GetValueOrDefault("model", ""));
            case CommandIntent.MemoryShow:
                return _memory.Show();
            case CommandIntent.MemorySaveRequest:
                return SetPending(_memory.CreateSaveApproval(command.Arguments.GetValueOrDefault("text", "")),
                    "Pending minnessparning skapad. Skriv approve för att spara eller cancel för att avbryta.");
            case CommandIntent.FileList:
                return _workspace.ListFiles(command.Arguments.GetValueOrDefault("folder", ""));
            case CommandIntent.FileRead:
                return _workspace.ReadFile(command.Arguments.GetValueOrDefault("path", ""));
            case CommandIntent.FileCreateRequest:
            case CommandIntent.FileWriteRequest:
            case CommandIntent.FileAppendRequest:
                return HandleFileMutation(command);
            case CommandIntent.TerminalPreview:
                return HandleTerminalPreview(command.Arguments.GetValueOrDefault("command", ""));
            case CommandIntent.ApprovalApprove:
                return ApprovePending();
            case CommandIntent.ApprovalCancel:
                return CancelPending();
            case CommandIntent.TtsSayRequest:
                return SetPending(_ttsCache.CreatePending(command.Arguments.GetValueOrDefault("text", "")),
                    "Pending TTS-cache skapad. Skriv approve för att spara cache-stub eller cancel för att avbryta.");
            case CommandIntent.WeatherShow:
                return await _weather.ShowAsync(cancellationToken);
            case CommandIntent.NormalChat:
                return await CompleteChatAsync(input, cancellationToken);
            default:
                return command.ValidationErrors.Count > 0
                    ? string.Join(Environment.NewLine, command.ValidationErrors)
                    : "Jag förstod inte kommandot. Skriv /hjälp.";
        }
    }

    private string HandleFileMutation(CommandResult command)
    {
        if (_pending.HasPending)
            return "Det finns redan en pending åtgärd. Skriv approve eller cancel först.";

        if (!_workspace.TryCreatePendingFileApproval(command, out var approval, out var reply))
            return reply;

        _pending.Set(approval);
        return reply;
    }

    private string HandleTerminalPreview(string requested)
    {
        if (_pending.HasPending)
            return "Det finns redan en pending åtgärd. Skriv approve eller cancel först.";

        if (!_terminal.TryCreatePreview(requested, out var approval, out var reply))
            return reply;

        _pending.Set(approval);
        return reply;
    }

    private string SetPending(PendingApprovalItem approval, string reply)
    {
        if (_pending.HasPending)
            return "Det finns redan en pending åtgärd. Skriv approve eller cancel först.";

        _pending.Set(approval);
        return reply + "\n\nPreview:\n" + Preview(approval.Content);
    }

    private string ApprovePending()
    {
        var current = _pending.Get();
        if (current is null)
            return "Det finns inget pending att godkänna.";

        _pending.Clear();
        return current.Type switch
        {
            PendingApprovalType.FileCreate or PendingApprovalType.FileWrite or PendingApprovalType.FileAppend =>
                _workspace.ApplyFileApproval(current),
            PendingApprovalType.TerminalRun => _terminal.RunApproved(current),
            PendingApprovalType.MemorySave => _memory.ApplySave(current),
            PendingApprovalType.TtsCacheWrite => _ttsCache.WriteApproved(current),
            _ => "Okänd pending-typ."
        };
    }

    private string CancelPending()
    {
        if (!_pending.HasPending)
            return "Det finns inget pending att avbryta.";

        _pending.Clear();
        return "Pending åtgärd avbröts. Inget kördes eller skrevs.";
    }

    private string SwitchModel(string model)
    {
        model = model.Trim();
        if (string.IsNullOrWhiteSpace(model))
            return "Modellnamn saknas.";

        _config.ModelName = model;
        return "Aktiv modell bytt till: " + _config.ModelName + "\nObs: config-filen uppdateras inte automatiskt i denna prototyp.";
    }

    private async Task<string> CompleteChatAsync(string input, CancellationToken cancellationToken)
    {
        try
        {
            return await _chatProvider.CompleteAsync(input, _config, _memory.BuildContext(), cancellationToken);
        }
        catch
        {
            return await _fallbackChatProvider.CompleteAsync(input, _config, _memory.BuildContext(), cancellationToken);
        }
    }

    private string BuildStatus()
    {
        return
            "Jarvis Free Native status\n" +
            "App root: " + _config.AppRoot + "\n" +
            "Workspace: " + _config.WorkspaceRoot + "\n" +
            "Modell: " + _config.ModelName + "\n" +
            "Pending: " + (_pending.Get()?.Type.ToString() ?? "ingen") + "\n" +
            "TTS-cache items: " + _ttsCache.CountCachedItems() + "\n" +
            "Säkerhet: lokala kommandon före LLM, writes/terminal kräver approval.";
    }

    private static string BuildTools()
    {
        return
            "Lokala verktyg:\n" +
            "- /status\n" +
            "- /fil lista [mapp]\n" +
            "- /fil läs <path>\n" +
            "- /fil skapa <path> = <text>\n" +
            "- /fil skriv <path> = <text>\n" +
            "- terminal preview <dotnet build|dotnet test|git status|ollama list|get current state>\n" +
            "- approve / cancel\n" +
            "- /minne visa, /minne spara <text>\n" +
            "- /säg <text> (TTS-cache-stub efter approval)\n" +
            "- voice: <transkript> (simulerar voice input genom samma router)\n" +
            "- väder (kräver OPENWEATHER_API_KEY som miljövariabel)";
    }

    private static string BuildHelp()
    {
        return
            "Jarvis Free Native är en separat, säker ProjectPixel/Free-Jarvis-inspirerad prototyp.\n\n" +
            "Exempel:\n" +
            "/status\n" +
            "/fil lista\n" +
            "/fil läs README.md\n" +
            "/fil skapa notes/test.md = hej\n" +
            "terminal preview dotnet build\n" +
            "approve\n" +
            "cancel\n" +
            "voice: lista filer\n\n" +
            "Normal chat skickas till lokal Ollama. Lokala actions fångas alltid före LLM.";
    }

    private static string Preview(string value)
    {
        if (value.Length <= 1000) return value;
        return value[..1000] + "\n[...preview trunkerad...]";
    }
}
