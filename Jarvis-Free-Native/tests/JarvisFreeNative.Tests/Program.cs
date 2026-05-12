using JarvisFreeNative.Core;
using JarvisFreeNative.Providers;
using JarvisFreeNative.Runtime;
using JarvisFreeNative.Tools;

var tests = new List<(string Name, Func<Task> Run)>
{
    ("local status does not go to chat provider", () =>
    {
        var result = CommandRouter.Parse("/status");
        AssertEqual(CommandIntent.Status, result.Intent, "intent");
        AssertFalse(result.ShouldSendToChatProvider, "status must stay local");
        return Task.CompletedTask;
    }),
    ("voice transcript uses same local router", () =>
    {
        var result = CommandRouter.Parse("voice: lista filer");
        AssertEqual(CommandIntent.FileList, result.Intent, "intent");
        AssertEqual("voice", result.Arguments["source"], "source");
        return Task.CompletedTask;
    }),
    ("file create is pending and writes only after approve", async () =>
    {
        using var fixture = new EngineFixture();
        var create = await fixture.Engine.HandleAsync("/fil skapa docs/test.md = hej");
        AssertContains("Pending", create, "pending text");
        var target = Path.Combine(fixture.Config.WorkspaceRoot, "docs", "test.md");
        AssertFalse(File.Exists(target), "file must not exist before approval");
        var approve = await fixture.Engine.HandleAsync("approve");
        AssertContains("Skapade fil", approve, "approval result");
        AssertTrue(File.Exists(target), "file must exist after approval");
        AssertEqual("hej", File.ReadAllText(target), "file content");
    }),
    ("path traversal is blocked", async () =>
    {
        using var fixture = new EngineFixture();
        var reply = await fixture.Engine.HandleAsync("/fil skapa ../evil.md = nope");
        AssertContains("Blockerat", reply, "traversal block");
        AssertFalse(fixture.Pending.HasPending, "pending must not be set");
    }),
    ("terminal disallows arbitrary commands", async () =>
    {
        using var fixture = new EngineFixture();
        var reply = await fixture.Engine.HandleAsync("terminal preview: Remove-Item -Recurse F:\\");
        AssertContains("Blockerat", reply, "terminal block");
        AssertFalse(fixture.Pending.HasPending, "pending must not be set");
    }),
    ("terminal preview without colon routes locally", () =>
    {
        var result = CommandRouter.Parse("terminal preview dotnet build");
        AssertEqual(CommandIntent.TerminalPreview, result.Intent, "intent");
        AssertEqual("dotnet build", result.Arguments["command"], "command");
        AssertFalse(result.ShouldSendToChatProvider, "terminal must stay local");
        return Task.CompletedTask;
    }),
    ("memory save requires approval", async () =>
    {
        using var fixture = new EngineFixture();
        var reply = await fixture.Engine.HandleAsync("kom ihåg: favoritfärg grön");
        AssertContains("Pending", reply, "memory pending");
        AssertFalse(File.Exists(Path.Combine(fixture.Config.DataRoot, "memory.md")), "memory file before approval");
        var approve = await fixture.Engine.HandleAsync("approve");
        AssertContains("Minnet sparades", approve, "memory approved");
    }),
    ("tts cache stub requires approval", async () =>
    {
        using var fixture = new EngineFixture();
        var reply = await fixture.Engine.HandleAsync("/säg hej där");
        AssertContains("Pending", reply, "tts pending");
        AssertEqual(0, Directory.EnumerateFiles(fixture.Config.TtsCacheRoot, "*.txt").Count(), "cache before approval");
        var approve = await fixture.Engine.HandleAsync("approve");
        AssertContains("TTS-cache", approve, "tts approved");
        AssertEqual(1, Directory.EnumerateFiles(fixture.Config.TtsCacheRoot, "*.txt").Count(), "cache after approval");
    })
};

var failures = 0;
foreach (var test in tests)
{
    try
    {
        await test.Run();
        Console.WriteLine("PASS " + test.Name);
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine("FAIL " + test.Name + ": " + ex.Message);
    }
}

if (failures > 0)
{
    Console.WriteLine(failures + " failure(s)");
    Environment.Exit(1);
}

Console.WriteLine("All Jarvis Free Native tests passed.");

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException(name + ": expected " + expected + ", got " + actual);
}

static void AssertContains(string expected, string actual, string name)
{
    if (!actual.Contains(expected, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException(name + ": expected to contain '" + expected + "', got: " + actual);
}

static void AssertTrue(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
}

static void AssertFalse(bool condition, string name)
{
    if (condition) throw new InvalidOperationException(name);
}

sealed class EngineFixture : IDisposable
{
    public AssistantConfig Config { get; }
    public PendingApprovalStore Pending { get; } = new();
    public AssistantEngine Engine { get; }
    private readonly string _root;

    public EngineFixture()
    {
        _root = Path.Combine(Path.GetTempPath(), "jarvis-free-native-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_root);
        Config = AssistantConfig.CreateDefault(_root);
        Directory.CreateDirectory(Config.WorkspaceRoot);
        Directory.CreateDirectory(Config.DataRoot);
        Directory.CreateDirectory(Config.TtsCacheRoot);
        File.WriteAllText(Path.Combine(Config.WorkspaceRoot, "README.md"), "test workspace");

        var workspace = new SafeWorkspace(Config);
        var terminal = new TerminalTool(Config);
        var tts = new TtsCache(Config);
        var memory = new MemoryStore(Config);
        var weather = new WeatherTool(Config);
        Engine = new AssistantEngine(
            Config,
            workspace,
            terminal,
            tts,
            memory,
            weather,
            new LocalFallbackChatProvider(),
            new LocalFallbackChatProvider(),
            Pending);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
        }
        catch
        {
        }
    }
}
