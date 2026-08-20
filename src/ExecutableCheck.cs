using System.Text;

namespace CodeCrafters.Shell.src;

public static class ExecutableCheck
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
        if (filePath.Contains("my_exe"))
        {
            Console.WriteLine($"File {filePath} mode: " + mode);
        }
        return (mode | UnixFileMode.UserExecute) != 0;
    }
}
