using System.Security.Cryptography;
using System.Text;
using JarvisFreeNative.Core;

namespace JarvisFreeNative.Tools;

public sealed class TtsCache
{
    private readonly AssistantConfig _config;

    public TtsCache(AssistantConfig config)
    {
        _config = config;
        Directory.CreateDirectory(_config.TtsCacheRoot);
    }

    public PendingApprovalItem CreatePending(string text)
    {
        return new PendingApprovalItem(PendingApprovalType.TtsCacheWrite, "tts-cache", text, DateTime.Now);
    }

    public string WriteApproved(PendingApprovalItem approval)
    {
        if (approval.Type != PendingApprovalType.TtsCacheWrite)
            return "Pending-typen är inte TTS-cache.";

        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(approval.Content))).ToLowerInvariant();
        var path = Path.Combine(_config.TtsCacheRoot, hash + ".txt");
        File.WriteAllText(path, approval.Content);
        return "TTS-cache sparad som textstub: " + path + "\nNästa integrationssteg kan byta denna stub mot riktig .mp3-provider.";
    }

    public int CountCachedItems()
    {
        return Directory.Exists(_config.TtsCacheRoot)
            ? Directory.EnumerateFiles(_config.TtsCacheRoot, "*.txt").Count()
            : 0;
    }
}
