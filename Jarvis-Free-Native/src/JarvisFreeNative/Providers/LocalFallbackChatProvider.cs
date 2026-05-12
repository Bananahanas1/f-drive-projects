using JarvisFreeNative.Core;

namespace JarvisFreeNative.Providers;

public sealed class LocalFallbackChatProvider : IChatProvider
{
    public Task<string> CompleteAsync(string userInput, AssistantConfig config, string memoryContext, CancellationToken cancellationToken = default)
    {
        var reply =
            "Ollama svarade inte, så jag stannar i lokalt läge.\n" +
            "Jag kan fortfarande köra säkra lokala kommandon: /status, /fil lista, /fil läs <path>, " +
            "/fil skapa <path> = <text>, terminal preview <kommando>, approve och cancel.\n\n" +
            "Din fråga var: " + userInput;
        return Task.FromResult(reply);
    }
}
