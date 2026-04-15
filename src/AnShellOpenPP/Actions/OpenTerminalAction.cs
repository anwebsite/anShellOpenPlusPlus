using System.Diagnostics;
using System.IO;

namespace AnShellOpenPP.Actions
{
    public class OpenTerminalAction : IAction
    {
        public void Execute(string targetPath)
        {
            var dir = targetPath;
            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                dir = Path.GetDirectoryName(targetPath);

            if (string.IsNullOrEmpty(dir)) return;

            // Fix for root directory paths like "D:\"
            // When passed as -d "D:\", the trailing \" is interpreted as escaped quote
            // Solution: remove trailing backslash, use "D:" instead of "D:\"
            bool isRootDir = dir.Length == 3 && dir[1] == ':' && (dir[2] == '\\' || dir[2] == '/');
            string terminalDir = isRootDir ? dir.Substring(0, 2) : dir; // "D:\" -> "D:"

            // Check for Windows Terminal
            var wtPath = FindWindowsTerminal();
            if (wtPath != null)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = wtPath,
                    Arguments = $"-d \"{terminalDir}\"",
                    UseShellExecute = false
                });
            }
            else
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    WorkingDirectory = dir,
                    UseShellExecute = true
                });
            }
        }

        private string FindWindowsTerminal()
        {
            // Try to find wt.exe in PATH
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "where",
                    Arguments = "wt.exe",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };
                var process = Process.Start(psi);
                var output = process.StandardOutput.ReadToEnd().Trim();
                process.WaitForExit();
                if (process.ExitCode == 0 && !string.IsNullOrEmpty(output))
                    return output.Split('\n')[0].Trim();
            }
            catch { }

            return null;
        }
    }
}
