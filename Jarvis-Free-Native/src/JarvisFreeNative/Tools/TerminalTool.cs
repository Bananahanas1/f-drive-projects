using System.Diagnostics;
using JarvisFreeNative.Core;

namespace JarvisFreeNative.Tools;

public sealed class TerminalTool
{
    private readonly AssistantConfig _config;

    public TerminalTool(AssistantConfig config)
    {
        _config = config;
    }

    public bool TryCreatePreview(string requested, out PendingApprovalItem approval, out string reply)
    {
        approval = new PendingApprovalItem(PendingApprovalType.None, "", "", DateTime.Now);

        if (!TryBuildSafeCommand(requested, out var command, out var workingDir, out var error))
        {
            reply = error;
            return false;
        }

        approval = new PendingApprovalItem(PendingApprovalType.TerminalRun, workingDir, command, DateTime.Now);
        reply =
            "Pending terminalkörning skapad. Inget har körts ännu.\n" +
            "Working directory: " + workingDir + "\n" +
            "Kommando: " + command + "\n\n" +
            "Skriv approve för att köra eller cancel för att avbryta.";
        return true;
    }

    public string RunApproved(PendingApprovalItem approval)
    {
        if (approval.Type != PendingApprovalType.TerminalRun)
            return "Pending-typen är inte terminal.";

        var workingDir = Path.GetFullPath(approval.Target);
        var root = Path.GetFullPath(_config.WorkspaceRoot);
        if (!IsInsideRoot(workingDir, root))
            return "Blockerat: terminal får bara köras i prototypens workspace.";

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -ExecutionPolicy Bypass -Command " + QuotePowerShellCommand(approval.Content),
                WorkingDirectory = workingDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process is null) return "Kunde inte starta PowerShell.";

            var output = new List<string>();
            var error = new List<string>();
            process.OutputDataReceived += (_, e) => { if (e.Data is not null) output.Add(e.Data); };
            process.ErrorDataReceived += (_, e) => { if (e.Data is not null) error.Add(e.Data); };
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            if (!process.WaitForExit(_config.TerminalTimeoutMs))
            {
                try { process.Kill(entireProcessTree: true); } catch { }
                return "Terminal stoppad efter timeout.\n\n" + Trim(string.Join(Environment.NewLine, output.Concat(error)));
            }

            process.WaitForExit();
            var combined = string.Join(Environment.NewLine, output.Concat(error));
            return "Terminal klart. Exit code " + process.ExitCode + "\n\n" + Trim(combined);
        }
        catch (Exception ex)
        {
            return "Terminal-fel: " + ex.Message;
        }
    }

    private bool TryBuildSafeCommand(string requested, out string command, out string workingDir, out string error)
    {
        command = "";
        workingDir = Path.GetFullPath(_config.WorkspaceRoot);
        error = "";
        var normalized = CommandRouter.Normalize(requested);

        if (normalized is "dotnet build" or "build")
        {
            command = "dotnet build";
            return true;
        }

        if (normalized is "dotnet test" or "test")
        {
            command = "dotnet test";
            return true;
        }

        if (normalized is "git status")
        {
            command = "git status";
            return true;
        }

        if (normalized is "ollama list" or "lista modeller")
        {
            command = "ollama list";
            return true;
        }

        if (normalized is "get current state" or "visa current state")
        {
            command = "if (Test-Path CURRENT_STATE.md) { Get-Content CURRENT_STATE.md | Select-Object -Last 80 } else { 'CURRENT_STATE.md saknas i workspace.' }";
            return true;
        }

        error =
            "Blockerat: terminalkommandot är inte tillåtet i prototypen.\n" +
            "Tillåtna kommandon: dotnet build, dotnet test, git status, ollama list, get current state.";
        return false;
    }

    private static bool IsInsideRoot(string fullPath, string fullRoot)
    {
        var root = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(fullPath.TrimEnd(Path.DirectorySeparatorChar), fullRoot.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
    }

    private static string QuotePowerShellCommand(string command)
    {
        return "\"" + command.Replace("\"", "\\\"") + "\"";
    }

    private static string Trim(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "(ingen output)";
        return value.Length <= 3000 ? value : value[..1800] + "\n[...trunkerat...]\n" + value[^900..];
    }
}
