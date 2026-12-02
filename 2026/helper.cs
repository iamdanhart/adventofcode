using System.IO;
using System.Runtime.CompilerServices;

public static class Helper
{
    /// <summary>
    /// Reads a file next to the calling source file and returns its contents as a string.
    /// </summary>
    /// <param name="filename">Name of the file to read, relative to the caller's directory.</param>
    /// <param name="callerFilePath">Filled in by the compiler with the caller's source path; don't pass it.</param>
    public static string ReadInput(
        string filename = "input.txt",
        [CallerFilePath] string callerFilePath = "")
    {
        return File.ReadAllText(ResolvePath(filename, callerFilePath));
    }

    /// <summary>
    /// Reads a file next to the calling source file and returns its lines
    /// (handles \n and \r\n; no empty entry for a trailing newline).
    /// </summary>
    public static string[] ReadInputLines(
        string filename = "input.txt",
        [CallerFilePath] string callerFilePath = "")
    {
        return File.ReadAllLines(ResolvePath(filename, callerFilePath));
    }

    private static string ResolvePath(string filename, string callerFilePath)
    {
        var directory = Path.GetDirectoryName(callerFilePath) ?? Directory.GetCurrentDirectory();
        return Path.Combine(directory, filename);
    }
}
