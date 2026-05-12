using System.Net.Http.Json;
using System.Text.Json;
using JarvisFreeNative.Core;

namespace JarvisFreeNative.Providers;

public sealed class OllamaChatProvider : IChatProvider
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    public async Task<string> CompleteAsync(string userInput, AssistantConfig config, string memoryContext, CancellationToken cancellationToken = default)
    {
        var systemPrompt =
            "Du är Jarvis Free Native, en svensk lokal assistent-prototyp.\n" +
            "Lokala kommandon har redan fångats av C# innan detta anrop. Påstå aldrig att du har skrivit filer, " +
            "kört terminalkommandon eller ändrat datorn. Be användaren använda approval-flödet för actions.\n" +
            "Svara kort och praktiskt.\n\n" +
            "Lokalt minne:\n" + memoryContext;

        var payload = new
        {
            model = config.ModelName,
            stream = false,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userInput }
            }
        };

        using var response = await Http.PostAsJsonAsync(config.OllamaEndpoint, payload, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return "Ollama svarade med fel: " + (int)response.StatusCode + " " + response.ReasonPhrase;

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("message", out var message) &&
            message.TryGetProperty("content", out var content))
        {
            return content.GetString()?.Trim() is { Length: > 0 } text
                ? text
                : "Ollama svarade tomt.";
        }

        return "Ollama svarade, men Jarvis kunde inte läsa svaret.";
    }
}
