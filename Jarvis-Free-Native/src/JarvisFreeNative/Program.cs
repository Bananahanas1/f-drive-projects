using JarvisFreeNative.Core;
using JarvisFreeNative.Providers;
using JarvisFreeNative.Runtime;
using JarvisFreeNative.Tools;

var appRoot = Directory.GetCurrentDirectory();
var config = AssistantConfig.LoadOrCreate(appRoot);
var workspace = new SafeWorkspace(config);
var pending = new PendingApprovalStore();
var terminal = new TerminalTool(config);
var ttsCache = new TtsCache(config);
var memory = new MemoryStore(config);
var weather = new WeatherTool(config);
var engine = new AssistantEngine(
    config,
    workspace,
    terminal,
    ttsCache,
    memory,
    weather,
    new OllamaChatProvider(),
    new LocalFallbackChatProvider(),
    pending);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Jarvis Free Native");
Console.WriteLine("Separat prototyp. Skriver bara i sin egen folder/workspace och kräver approval för riskabla actions.");
Console.WriteLine("Skriv /hjälp för kommandon. Skriv exit för att avsluta.");
Console.WriteLine();

while (true)
{
    Console.Write("du> ");
    var input = Console.ReadLine();
    if (input is null) break;

    if (input.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
        input.Equals("quit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    var reply = await engine.HandleAsync(input);
    Console.WriteLine("jarvis> " + reply);
    Console.WriteLine();
}
