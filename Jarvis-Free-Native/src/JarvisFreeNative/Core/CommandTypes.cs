namespace JarvisFreeNative.Core;

public enum CommandIntent
{
    Unknown,
    NormalChat,
    Help,
    Status,
    Tools,
    MemoryShow,
    MemorySaveRequest,
    FileList,
    FileRead,
    FileCreateRequest,
    FileWriteRequest,
    FileAppendRequest,
    TerminalPreview,
    ApprovalApprove,
    ApprovalCancel,
    ModelShow,
    ModelSwitch,
    TtsSayRequest,
    WeatherShow
}

public enum CommandRisk
{
    SafeRead,
    SafeUi,
    WritesInternalCache,
    WritesFile,
    RunsTerminal,
    DangerousBlocked
}

public sealed class CommandResult
{
    public CommandIntent Intent { get; init; } = CommandIntent.Unknown;
    public CommandRisk Risk { get; init; } = CommandRisk.SafeRead;
    public string ToolName { get; init; } = "";
    public Dictionary<string, string> Arguments { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public bool RequiresApproval { get; init; }
    public bool ShouldSendToChatProvider { get; init; }
    public List<string> ValidationErrors { get; init; } = new();
}
