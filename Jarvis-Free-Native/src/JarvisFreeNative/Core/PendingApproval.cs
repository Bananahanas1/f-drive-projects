namespace JarvisFreeNative.Core;

public enum PendingApprovalType
{
    None,
    FileCreate,
    FileWrite,
    FileAppend,
    TerminalRun,
    MemorySave,
    TtsCacheWrite
}

public sealed record PendingApprovalItem(
    PendingApprovalType Type,
    string Target,
    string Content,
    DateTime CreatedAt,
    bool RequiresUserApproval = true);

public sealed class PendingApprovalStore
{
    public PendingApprovalItem? Current { get; private set; }
    public bool HasPending => Current is not null;

    public void Set(PendingApprovalItem item) => Current = item;
    public PendingApprovalItem? Get() => Current;
    public void Clear() => Current = null;
}
