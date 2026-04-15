using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class OpenPowerShellAction : IAction
    {
        public void Execute(string targetPath)
        {
            var dir = GetTargetDirectory(targetPath);
            if (string.IsNullOrEmpty(dir)) return;

            // Check for PowerShell
            var psPath = FindPowerShell();
            if (psPath != null)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = psPath,
                    Arguments = $"-NoExit -Command \"Set-Location -LiteralPath '{dir}'\"",
                    UseShellExecute = false
                });
            }
            else
            {
                MessageBox.Show(
                    Lang.Get("msg_powershell_not_found"),
                    Lang.Get("msg_error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        protected string GetTargetDirectory(string targetPath)
        {
            var dir = targetPath;
            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                dir = Path.GetDirectoryName(targetPath);
            return dir;
        }

        private string FindPowerShell()
        {
            // Try PowerShell Core (pwsh) first, then Windows PowerShell (powershell)
            string[] psCommands = { "pwsh.exe", "powershell.exe" };
            foreach (var cmd in psCommands)
            {
                try
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "where",
                        Arguments = cmd,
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
            }
            return null;
        }
    }
}
