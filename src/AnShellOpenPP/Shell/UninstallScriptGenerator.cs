using System;
using System.IO;
using System.Text;

namespace AnShellOpenPP.Shell
{
    public class UninstallScriptGenerator
    {
        private const string AppDataFolder = "AnShellOpenPP";
        private const string ScriptName = "uninstall.cmd";

        public void Generate(string exeDir)
        {
            var script = BuildScript();

            // Location A: Program directory
            var pathA = Path.Combine(exeDir, ScriptName);
            File.WriteAllText(pathA, script, Encoding.Default);

            // Location B: %APPDATA%
            var appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                AppDataFolder);
            if (!Directory.Exists(appDataDir))
                Directory.CreateDirectory(appDataDir);
            var pathB = Path.Combine(appDataDir, ScriptName);
            File.WriteAllText(pathB, script, Encoding.Default);
        }

        public void CleanupAppData()
        {
            var appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                AppDataFolder);
            try
            {
                if (Directory.Exists(appDataDir))
                    Directory.Delete(appDataDir, true);
            }
            catch { }
        }

        private string BuildScript()
        {
            var sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("chcp 65001 >nul 2>&1");
            sb.AppendLine("echo ============================================");
            sb.AppendLine("echo   An Shell Open++ - Uninstall Script");
            sb.AppendLine("echo ============================================");
            sb.AppendLine("echo.");
            sb.AppendLine("echo Removing Shell extension registry entries...");
            sb.AppendLine("echo.");

            foreach (var root in ShellRegistrar.GetRegistryRoots())
            {
                var path = $@"HKCU\{root}\{ShellRegistrar.GetMenuKey()}";
                sb.AppendLine($"reg delete \"{path}\" /f >nul 2>&1");
            }

            sb.AppendLine("echo.");
            sb.AppendLine("echo Done! An Shell Open++ has been uninstalled from the context menu.");
            sb.AppendLine("echo.");
            sb.AppendLine("pause");
            return sb.ToString();
        }
    }
}
