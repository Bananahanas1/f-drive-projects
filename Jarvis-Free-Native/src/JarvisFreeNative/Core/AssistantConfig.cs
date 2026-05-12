using System.Text.Json;

namespace JarvisFreeNative.Core;

public sealed class AssistantConfig
{
    public string AppRoot { get; set; } = "";
    public string WorkspaceRoot { get; set; } = "";
    public string DataRoot { get; set; } = "";
    public string TtsCacheRoot { get; set; } = "";
    public string OllamaEndpoint { get; set; } = "http://127.0.0.1:11434/api/chat";
    public string ModelName { get; set; } = "qwen2.5-coder:7b";
    public string City { get; set; } = "Stockholm";
    public int TerminalTimeoutMs { get; set; } = 120000;
    public List<string> AllowedWriteExtensions { get; set; } = new()
    {
        ".md", ".txt", ".json", ".cs", ".html", ".css", ".js", ".ps1"
    };

    public static AssistantConfig CreateDefault(string appRoot)
    {
        var fullRoot = Path.GetFullPath(appRoot);
        return new AssistantConfig
        {
            AppRoot = fullRoot,
            WorkspaceRoot = Path.Combine(fullRoot, "workspace"),
            DataRoot = Path.Combine(fullRoot, "data"),
            TtsCacheRoot = Path.Combine(fullRoot, ".tts_cache"),
            City = Environment.GetEnvironmentVariable("CITY") is { Length: > 0 } city ? city : "Stockholm"
        };
    }

    public static AssistantConfig LoadOrCreate(string appRoot)
    {
        var fullRoot = Path.GetFullPath(appRoot);
        var configDir = Path.Combine(fullRoot, "config");
        Directory.CreateDirectory(configDir);
        var path = Path.Combine(configDir, "settings.json");

        AssistantConfig config;
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            config = JsonSerializer.Deserialize<AssistantConfig>(json) ?? CreateDefault(fullRoot);
            config.AppRoot = fullRoot;
        }
        else
        {
            config = CreateDefault(fullRoot);
            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        Directory.CreateDirectory(config.WorkspaceRoot);
        Directory.CreateDirectory(config.DataRoot);
        Directory.CreateDirectory(config.TtsCacheRoot);
        return config;
    }
}
