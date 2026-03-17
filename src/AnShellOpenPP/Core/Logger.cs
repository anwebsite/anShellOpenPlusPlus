using System;
using System.IO;
using System.Reflection;

namespace AnShellOpenPP.Core
{
    public static class Logger
    {
        private static readonly string LogPath;
        private static readonly object Lock = new object();

        static Logger()
        {
            var exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            LogPath = Path.Combine(exeDir, "debug.log");
        }

        public static void Log(string message)
        {
            if (!AppConfig.Instance.EnableLog) return;
            lock (Lock)
            {
                try
                {
                    var line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}{Environment.NewLine}";
                    File.AppendAllText(LogPath, line);
                }
                catch { }
            }
        }
    }
}
