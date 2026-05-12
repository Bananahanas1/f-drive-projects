using JarvisFreeNative.Core;

namespace JarvisFreeNative.Tools;

public sealed class SafeWorkspace
{
    private readonly AssistantConfig _config;
    private readonly HashSet<string> _allowedWriteExtensions;
    private static readonly HashSet<string> ExcludedDirs = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin", "obj", "dist", ".git", "node_modules", ".vs", ".nuget", ".tmp", ".checkpoints"
    };

    public SafeWorkspace(AssistantConfig config)
    {
        _config = config;
        _allowedWriteExtensions = new HashSet<string>(config.AllowedWriteExtensions, StringComparer.OrdinalIgnoreCase);
        Directory.CreateDirectory(_config.WorkspaceRoot);
    }

    public string ListFiles(string folder)
    {
        if (!TryResolveFolder(folder, out var fullFolder, out var error))
            return error;

        var root = FullWorkspaceRoot();
        var files = new List<string>();
        foreach (var file in Directory.EnumerateFiles(fullFolder, "*", SearchOption.AllDirectories))
        {
            var rel = Path.GetRelativePath(root, file).Replace("\\", "/");
            if (IsExcluded(rel)) continue;
            files.Add(rel);
            if (files.Count >= 200) break;
        }

        return files.Count == 0 ? "Inga filer hittades i workspace." : string.Join(Environment.NewLine, files);
    }

    public string ReadFile(string relativePath)
    {
        if (!TryResolveFile(relativePath, mustExist: true, out var fullPath, out var cleanPath, out var error))
            return error;

        try
        {
            var info = new FileInfo(fullPath);
            if (info.Length > 200_000)
                return "Filen är för stor för prototyp-läsning (>200 KB): " + cleanPath;

            return File.ReadAllText(fullPath);
        }
        catch (Exception ex)
        {
            return "Kunde inte läsa filen: " + ex.Message;
        }
    }

    public bool TryCreatePendingFileApproval(CommandResult command, out PendingApprovalItem approval, out string reply)
    {
        approval = new PendingApprovalItem(PendingApprovalType.None, "", "", DateTime.Now);
        var path = command.Arguments.GetValueOrDefault("path", "").Trim();
        var text = command.Arguments.GetValueOrDefault("text", "");

        var mustExist = command.Intent is CommandIntent.FileWriteRequest or CommandIntent.FileAppendRequest;
        if (!TryResolveFile(path, mustExist, out var fullPath, out var cleanPath, out var error))
        {
            reply = error;
            return false;
        }

        var ext = Path.GetExtension(cleanPath);
        if (!_allowedWriteExtensions.Contains(ext))
        {
            reply = "Blockerat: prototypen får bara skriva " + string.Join(", ", _allowedWriteExtensions) +
                    ". Denna filtyp är read-only: " + ext;
            return false;
        }

        if (command.Intent == CommandIntent.FileCreateRequest && File.Exists(fullPath))
        {
            reply = "Filen finns redan: " + cleanPath + ". Använd /fil skriv om du vill ersätta den.";
            return false;
        }

        var type = command.Intent switch
        {
            CommandIntent.FileCreateRequest => PendingApprovalType.FileCreate,
            CommandIntent.FileAppendRequest => PendingApprovalType.FileAppend,
            _ => PendingApprovalType.FileWrite
        };

        approval = new PendingApprovalItem(type, cleanPath, text, DateTime.Now);
        reply =
            "Pending filåtgärd skapad. Inget har skrivits ännu.\n" +
            "Typ: " + type + "\n" +
            "Fil: " + cleanPath + "\n" +
            "Full sökväg: " + fullPath + "\n\n" +
            "Preview:\n" + Preview(text) + "\n\n" +
            "Skriv approve för att godkänna eller cancel för att avbryta.";
        return true;
    }

    public string ApplyFileApproval(PendingApprovalItem approval)
    {
        if (approval.Type is not (PendingApprovalType.FileCreate or PendingApprovalType.FileWrite or PendingApprovalType.FileAppend))
            return "Pending-typen är inte en filåtgärd.";

        if (!TryResolveFile(approval.Target, mustExist: approval.Type != PendingApprovalType.FileCreate,
                out var fullPath, out var cleanPath, out var error))
            return error;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            if (approval.Type == PendingApprovalType.FileCreate)
            {
                if (File.Exists(fullPath)) return "Filen finns redan: " + cleanPath;
                File.WriteAllText(fullPath, approval.Content);
                return "Skapade fil efter approval: " + cleanPath;
            }

            if (approval.Type == PendingApprovalType.FileAppend)
            {
                File.AppendAllText(fullPath, approval.Content);
                return "La till text efter approval: " + cleanPath;
            }

            File.WriteAllText(fullPath, approval.Content);
            return "Skrev fil efter approval: " + cleanPath;
        }
        catch (Exception ex)
        {
            return "Kunde inte utföra filåtgärden: " + ex.Message;
        }
    }

    public bool TryResolveFile(string relativePath, bool mustExist, out string fullPath, out string cleanPath, out string error)
    {
        fullPath = "";
        cleanPath = "";
        error = "";

        var raw = (relativePath ?? "").Trim().Trim('"').Replace("/", "\\");
        if (string.IsNullOrWhiteSpace(raw))
        {
            error = "Sökväg saknas.";
            return false;
        }

        if (Path.IsPathRooted(raw))
        {
            error = "Blockerat: använd relativ sökväg inne i prototypens workspace, inte full disk-sökväg.";
            return false;
        }

        var root = FullWorkspaceRoot();
        var combined = Path.GetFullPath(Path.Combine(root, raw));
        if (!IsInsideRoot(combined, root))
        {
            error = "Blockerat: path traversal utanför workspace.";
            return false;
        }

        cleanPath = Path.GetRelativePath(root, combined).Replace("\\", "/");
        if (IsExcluded(cleanPath))
        {
            error = "Blockerat: den sökvägen ligger i en exkluderad mapp.";
            return false;
        }

        if (mustExist && !File.Exists(combined))
        {
            error = "Filen finns inte: " + cleanPath;
            return false;
        }

        fullPath = combined;
        return true;
    }

    private bool TryResolveFolder(string relativeFolder, out string fullFolder, out string error)
    {
        fullFolder = "";
        error = "";
        var raw = (relativeFolder ?? "").Trim().Trim('"').Replace("/", "\\");
        if (Path.IsPathRooted(raw))
        {
            error = "Blockerat: använd relativ mapp inne i workspace.";
            return false;
        }

        var root = FullWorkspaceRoot();
        var combined = Path.GetFullPath(Path.Combine(root, raw));
        if (!IsInsideRoot(combined, root))
        {
            error = "Blockerat: path traversal utanför workspace.";
            return false;
        }

        if (!Directory.Exists(combined))
        {
            error = "Mappen finns inte: " + relativeFolder;
            return false;
        }

        fullFolder = combined;
        return true;
    }

    private string FullWorkspaceRoot() => Path.GetFullPath(_config.WorkspaceRoot);

    private static bool IsInsideRoot(string fullPath, string fullRoot)
    {
        var root = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(fullPath.TrimEnd(Path.DirectorySeparatorChar), fullRoot.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsExcluded(string relativePath)
    {
        return relativePath.Split('/', '\\').Any(part => ExcludedDirs.Contains(part));
    }

    private static string Preview(string text)
    {
        if (text.Length <= 1000) return text;
        return text[..1000] + "\n[...preview trunkerad...]";
    }
}
