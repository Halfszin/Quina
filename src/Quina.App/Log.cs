using System;
using System.IO;

namespace Quina;

static class Log
{
    static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Quina");
    public static readonly string FilePath = Path.Combine(Dir, "marco0.log");

    public static void Write(string message)
    {
        Directory.CreateDirectory(Dir);
        File.AppendAllText(FilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}{Environment.NewLine}");
    }
}
