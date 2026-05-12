using JarvisFreeNative.Core;

namespace JarvisFreeNative.Tools;

public sealed class MemoryStore
{
    private readonly AssistantConfig _config;
    private string MemoryPath => Path.Combine(_config.DataRoot, "memory.md");

    public MemoryStore(AssistantConfig config)
    {
        _config = config;
        Directory.CreateDirectory(_config.DataRoot);
    }

    public PendingApprovalItem CreateSaveApproval(string text)
    {
        return new PendingApprovalItem(PendingApprovalType.MemorySave, "data/memory.md", text, DateTime.Now);
    }

    public string ApplySave(PendingApprovalItem approval)
    {
        if (approval.Type != PendingApprovalType.MemorySave)
            return "Pending-typen är inte minne.";

        var block =
            "## " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
            approval.Content.Trim() + Environment.NewLine + Environment.NewLine;
        File.AppendAllText(MemoryPath, block);
        return "Minnet sparades efter approval.";
    }

    public string Show()
    {
        if (!File.Exists(MemoryPath)) return "Inget minne sparat ännu.";
        var text = File.ReadAllText(MemoryPath);
        return string.IsNullOrWhiteSpace(text) ? "Minnet är tomt." : text;
    }

    public string BuildContext(int maxChars = 2000)
    {
        if (!File.Exists(MemoryPath)) return "(inget lokalt minne ännu)";
        var text = File.ReadAllText(MemoryPath);
        if (text.Length <= maxChars) return text;
        return text[^maxChars..];
    }
}
