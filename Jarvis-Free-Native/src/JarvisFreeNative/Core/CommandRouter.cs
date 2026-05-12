namespace JarvisFreeNative.Core;

public static class CommandRouter
{
    public static string[] SplitFileCommandArguments(string raw, int maxParts = 2)
    {
        var s = raw ?? "";
        var eqIdx = s.IndexOf('=');
        var pipeIdx = s.IndexOf('|');

        if (eqIdx >= 0 && (pipeIdx < 0 || eqIdx < pipeIdx))
            return s.Split('=', maxParts);

        if (pipeIdx >= 0)
            return s.Split('|', maxParts);

        return new[] { s };
    }

    public static CommandResult Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return new CommandResult
            {
                Intent = CommandIntent.Unknown,
                ToolName = "empty",
                ShouldSendToChatProvider = false,
                ValidationErrors = { "Skriv något först." }
            };
        }

        var raw = input.Trim();

        if (raw.StartsWith("voice:", StringComparison.OrdinalIgnoreCase))
        {
            var transcript = raw["voice:".Length..].Trim();
            var routed = Parse(transcript);
            routed.Arguments["source"] = "voice";
            routed.Arguments["transcript"] = transcript;
            return routed;
        }

        if (raw.StartsWith("/", StringComparison.Ordinal))
            return ParseSlash(raw[1..].Trim(), raw);

        return ParseNatural(raw);
    }

    private static CommandResult ParseSlash(string body, string original)
    {
        var command = Normalize(body);

        if (command is "hjalp" or "help")
            return Local(CommandIntent.Help, "help.show");

        if (command == "status")
            return Local(CommandIntent.Status, "status.show");

        if (command is "tools" or "verktyg")
            return Local(CommandIntent.Tools, "tools.list");

        if (command is "modell" or "model")
            return Local(CommandIntent.ModelShow, "model.show");

        if (command.StartsWith("modell byt ") || command.StartsWith("model set "))
        {
            var target = body.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 3
                ? string.Join(" ", body.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(2))
                : "";
            return Local(CommandIntent.ModelSwitch, "model.switch", new() { ["model"] = target });
        }

        if (command is "minne visa" or "memory show")
            return Local(CommandIntent.MemoryShow, "memory.show");

        if (command.StartsWith("minne spara ") || command.StartsWith("memory save "))
        {
            var text = TailAfterWordCount(body, 2);
            return Local(CommandIntent.MemorySaveRequest, "memory.save.request",
                new() { ["text"] = text }, CommandRisk.WritesFile, requiresApproval: true);
        }

        if (command == "fil lista" || command.StartsWith("fil lista ") || command == "file list" || command.StartsWith("file list "))
        {
            var folder = TailAfterWordCount(body, 2);
            return Local(CommandIntent.FileList, "file.list", new() { ["folder"] = folder });
        }

        if (command.StartsWith("fil las ") || command.StartsWith("fil läs ") || command.StartsWith("file read "))
        {
            var path = command.StartsWith("file ") ? TailAfterWordCount(body, 2) : TailAfterWordCount(body, 2);
            return Local(CommandIntent.FileRead, "file.read", new() { ["path"] = path });
        }

        if (command.StartsWith("fil skapa ") || command.StartsWith("file create "))
        {
            var raw = command.StartsWith("file ") ? TailAfterWordCount(body, 2) : TailAfterWordCount(body, 2);
            return ParseFileMutation(raw, CommandIntent.FileCreateRequest, "file.create.request");
        }

        if (command.StartsWith("fil skriv ") || command.StartsWith("file write "))
        {
            var raw = command.StartsWith("file ") ? TailAfterWordCount(body, 2) : TailAfterWordCount(body, 2);
            return ParseFileMutation(raw, CommandIntent.FileWriteRequest, "file.write.request");
        }

        if (command.StartsWith("terminal preview "))
        {
            return Local(CommandIntent.TerminalPreview, "terminal.preview",
                new() { ["command"] = TailAfterWordCount(body, 2) }, CommandRisk.RunsTerminal, requiresApproval: true);
        }

        if (command is "terminal godkann" or "terminal godkänn" or "terminal approve")
            return Local(CommandIntent.ApprovalApprove, "approval.approve");

        if (command is "terminal avbryt" or "terminal cancel")
            return Local(CommandIntent.ApprovalCancel, "approval.cancel");

        if (command.StartsWith("sag ") || command.StartsWith("säg ") || command.StartsWith("say "))
        {
            var text = TailAfterWordCount(body, 1);
            return Local(CommandIntent.TtsSayRequest, "tts.say.request",
                new() { ["text"] = text }, CommandRisk.WritesInternalCache, requiresApproval: true);
        }

        if (command is "vader" or "väder" or "weather")
            return Local(CommandIntent.WeatherShow, "weather.show");

        return new CommandResult
        {
            Intent = CommandIntent.Unknown,
            ToolName = "slash.unknown",
            ShouldSendToChatProvider = false,
            ValidationErrors = { "Okänt slash-kommando: /" + body + "\nSkriv /hjälp." }
        };
    }

    private static CommandResult ParseNatural(string raw)
    {
        var command = Normalize(raw);

        if (command is "hjalp" or "help" or "kommandohjalp")
            return Local(CommandIntent.Help, "help.show");

        if (command == "status")
            return Local(CommandIntent.Status, "status.show");

        if (command is "verktyg" or "tools")
            return Local(CommandIntent.Tools, "tools.list");

        if (command is "godkann" or "godkänn" or "approve" or "bekrafta" or "bekräfta")
            return Local(CommandIntent.ApprovalApprove, "approval.approve");

        if (command is "avbryt" or "cancel" or "stoppa")
            return Local(CommandIntent.ApprovalCancel, "approval.cancel");

        if (command is "visa minne" or "minne" or "memory")
            return Local(CommandIntent.MemoryShow, "memory.show");

        if (command.StartsWith("kom ihag:") || command.StartsWith("kom ihåg:") || command.StartsWith("minne:"))
        {
            var text = raw[(raw.IndexOf(':') + 1)..].Trim();
            return Local(CommandIntent.MemorySaveRequest, "memory.save.request",
                new() { ["text"] = text }, CommandRisk.WritesFile, requiresApproval: true);
        }

        if (command is "lista filer" or "visa filer")
            return Local(CommandIntent.FileList, "file.list", new() { ["folder"] = "" });

        if (command.StartsWith("las fil:") || command.StartsWith("läs fil:") || command.StartsWith("read file:"))
            return Local(CommandIntent.FileRead, "file.read", new() { ["path"] = AfterColon(raw) });

        if (command.StartsWith("skapa fil:") || command.StartsWith("create file:"))
            return ParseFileMutation(AfterColon(raw), CommandIntent.FileCreateRequest, "file.create.request");

        if (command.StartsWith("skriv fil:") || command.StartsWith("write file:"))
            return ParseFileMutation(AfterColon(raw), CommandIntent.FileWriteRequest, "file.write.request");

        if (command.StartsWith("lagg till fil:") || command.StartsWith("lägg till fil:") || command.StartsWith("append file:"))
            return ParseFileMutation(AfterColon(raw), CommandIntent.FileAppendRequest, "file.append.request");

        if (command.StartsWith("terminal preview:"))
            return Local(CommandIntent.TerminalPreview, "terminal.preview",
                new() { ["command"] = AfterColon(raw) }, CommandRisk.RunsTerminal, requiresApproval: true);

        if (command.StartsWith("terminal preview "))
            return Local(CommandIntent.TerminalPreview, "terminal.preview",
                new() { ["command"] = raw.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries).Length >= 3
                    ? raw.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries)[2].Trim()
                    : "" }, CommandRisk.RunsTerminal, requiresApproval: true);

        if (command is "bygg projektet" or "kor build" or "kör build" or "bygg projektet men fraga forst" or "bygg projektet men fråga först")
            return Local(CommandIntent.TerminalPreview, "terminal.preview",
                new() { ["command"] = "dotnet build" }, CommandRisk.RunsTerminal, requiresApproval: true);

        if (command.StartsWith("sag:") || command.StartsWith("säg:") || command.StartsWith("say:"))
            return Local(CommandIntent.TtsSayRequest, "tts.say.request",
                new() { ["text"] = AfterColon(raw) }, CommandRisk.WritesInternalCache, requiresApproval: true);

        if (command is "vader" or "väder" or "weather")
            return Local(CommandIntent.WeatherShow, "weather.show");

        return new CommandResult
        {
            Intent = CommandIntent.NormalChat,
            Risk = CommandRisk.SafeRead,
            ToolName = "chat.ollama",
            ShouldSendToChatProvider = true
        };
    }

    private static CommandResult ParseFileMutation(string raw, CommandIntent intent, string toolName)
    {
        var parts = SplitFileCommandArguments(raw, 2);
        var path = parts.Length > 0 ? parts[0].Trim() : "";
        var text = parts.Length > 1 ? parts[1].Trim() : "";
        return Local(intent, toolName, new() { ["path"] = path, ["text"] = text },
            CommandRisk.WritesFile, requiresApproval: true);
    }

    private static CommandResult Local(
        CommandIntent intent,
        string tool,
        Dictionary<string, string>? args = null,
        CommandRisk risk = CommandRisk.SafeRead,
        bool requiresApproval = false)
    {
        return new CommandResult
        {
            Intent = intent,
            ToolName = tool,
            Arguments = args ?? new(StringComparer.OrdinalIgnoreCase),
            Risk = risk,
            RequiresApproval = requiresApproval,
            ShouldSendToChatProvider = false
        };
    }

    private static string AfterColon(string value)
    {
        var idx = value.IndexOf(':');
        return idx < 0 ? "" : value[(idx + 1)..].Trim();
    }

    private static string TailAfterWordCount(string value, int wordsToSkip)
    {
        var parts = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length <= wordsToSkip ? "" : string.Join(" ", parts.Skip(wordsToSkip)).Trim();
    }

    public static string Normalize(string value)
    {
        var normalized = value.Trim().ToLowerInvariant()
            .Replace("å", "a")
            .Replace("ä", "a")
            .Replace("ö", "o");

        return string.Join(" ", normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
