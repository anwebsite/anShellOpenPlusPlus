using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class OpenWslAction : IAction
    {
        public void Execute(string targetPath)
        {
            var dir = GetTargetDirectory(targetPath);
            if (string.IsNullOrEmpty(dir)) return;

            // Check for WSL
            if (!IsWslInstalled())
            {
                MessageBox.Show(
                    Lang.Get("msg_wsl_not_found"),
                    Lang.Get("msg_error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Convert Windows path to WSL path format
            var wslPath = ConvertToWslPath(dir);

            Process.Start(new ProcessStartInfo
            {
                FileName = "wsl.exe",
                Arguments = $"--cd \"{wslPath}\"",
                UseShellExecute = false
            });
        }

        protected string GetTargetDirectory(string targetPath)
        {
            var dir = targetPath;
            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                dir = Path.GetDirectoryName(targetPath);
            return dir;
        }

        private bool IsWslInstalled()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "wsl.exe",
                    Arguments = "--status",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true
                };
                var process = Process.Start(psi);
                process.WaitForExit(5000);
                return true; // If wsl.exe exists, consider it installed
            }
            catch
            {
                return false;
            }
        }

        private string ConvertToWslPath(string windowsPath)
        {
            // Convert "D:\path" to "/mnt/d/path"
            if (windowsPath.Length >= 2 && windowsPath[1] == ':')
            {
                var drive = char.ToLower(windowsPath[0]);
                var path = windowsPath.Substring(2).Replace('\\', '/');
                return $"/mnt/{drive}{path}";
            }
            return windowsPath.Replace('\\', '/');
        }
    }
}
