using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Actions
{
    public class OpenCmdAction : IAction
    {
        public void Execute(string targetPath)
        {
            var dir = GetTargetDirectory(targetPath);
            if (string.IsNullOrEmpty(dir)) return;

            // CMD always exists on Windows
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                WorkingDirectory = dir,
                UseShellExecute = true
            });
        }

        protected string GetTargetDirectory(string targetPath)
        {
            var dir = targetPath;
            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                dir = Path.GetDirectoryName(targetPath);
            return dir;
        }
    }
}
