using JarvisFreeNative.Core;

namespace JarvisFreeNative.Providers;

public interface IChatProvider
{
    Task<string> CompleteAsync(string userInput, AssistantConfig config, string memoryContext, CancellationToken cancellationToken = default);
}
