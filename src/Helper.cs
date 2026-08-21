using System.Text;

namespace CodeCrafters.Shell.src;

public static class Helper
{
    public static bool CheckIsExecutable(string filePath)
    {
        if (OperatingSystem.IsWindows())
        {
            var firstBytes = new byte[2];
            using (var fileStream = File.Open(filePath, FileMode.Open))
            {
                fileStream.ReadExactly(firstBytes, 0, 2);
            }
            return Encoding.UTF8.GetString(firstBytes) == "MZ";
        }
        var mode = File.GetUnixFileMode(filePath);
        return (mode & UnixFileMode.UserExecute) != 0;
    }

    public static bool GetExecutablePath(string executable, out string filePath)
    {
        var separator = Path.PathSeparator;
        var paths = (Environment.GetEnvironmentVariable("PATH") as string)?.Split(separator) ?? [];
        foreach (var path in paths)
        {
            var actualPath = Environment.ExpandEnvironmentVariables(path);
            if (!Directory.Exists(path))
            {
                continue;
            }
            var files = Directory.GetFiles(actualPath, "*", new EnumerationOptions { MaxRecursionDepth = 0 });
            filePath = files.FirstOrDefault(x => executable == Path.GetFileNameWithoutExtension(x)) ?? string.Empty;
            if (string.IsNullOrEmpty(filePath))
            {
                continue;
            }

            if (!Helper.CheckIsExecutable(filePath))
            {
                continue;
            }
            return true;
        }

        filePath = string.Empty;
        return false;
    }
}
