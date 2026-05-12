namespace JarvisFreeNative.Core;

public static class CommandValidator
{
    public static List<string> Validate(CommandResult command)
    {
        var errors = new List<string>();
        errors.AddRange(command.ValidationErrors);

        switch (command.Intent)
        {
            case CommandIntent.FileRead:
                Require(command, "path", "Sökväg saknas.", errors);
                break;
            case CommandIntent.FileCreateRequest:
            case CommandIntent.FileWriteRequest:
            case CommandIntent.FileAppendRequest:
                Require(command, "path", "Sökväg saknas.", errors);
                Require(command, "text", "Text/innehåll saknas.", errors);
                RequireApproval(command, "Filändring måste kräva pending approval.", errors);
                break;
            case CommandIntent.TerminalPreview:
                Require(command, "command", "Terminalkommando saknas.", errors);
                RequireApproval(command, "Terminalkörning måste kräva preview och approval.", errors);
                break;
            case CommandIntent.MemorySaveRequest:
            case CommandIntent.TtsSayRequest:
                Require(command, "text", "Text saknas.", errors);
                RequireApproval(command, "Denna åtgärd ska gå via pending approval.", errors);
                break;
            case CommandIntent.ModelSwitch:
                Require(command, "model", "Modellnamn saknas.", errors);
                break;
        }

        return errors;
    }

    private static void Require(CommandResult command, string key, string message, List<string> errors)
    {
        if (!command.Arguments.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
            errors.Add(message);
    }

    private static void RequireApproval(CommandResult command, string message, List<string> errors)
    {
        if (!command.RequiresApproval)
            errors.Add(message);
    }
}
