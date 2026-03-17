using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;
using AnShellOpenPP.Core;
using AnShellOpenPP.I18n;

namespace AnShellOpenPP.Shell
{
    public class ShellRegistrar
    {
        private const string MenuKey = "AnShellOpenPP";
        private static readonly string[] RegistryRoots = new[]
        {
            @"Software\Classes\*\shell",
            @"Software\Classes\Directory\shell",
            @"Software\Classes\Directory\Background\shell"
        };

        public void Install(IEnumerable<PluginInfo> plugins, string exePath)
        {
            var pluginList = plugins.ToList();

            foreach (var root in RegistryRoots)
            {
                var menuPath = $@"{root}\{MenuKey}";
                using (var key = Registry.CurrentUser.CreateSubKey(menuPath))
                {
                    key.SetValue("", Lang.Get("menu_parent_title"));
                    key.SetValue("Icon", $"\"{exePath}\",0");
                    key.SetValue("SubCommands", "");
                }

                // Create sub-commands
                var shellPath = $@"{menuPath}\shell";
                for (int i = 0; i < pluginList.Count; i++)
                {
                    var plugin = pluginList[i];
                    var subKey = $"{i:D3}_{plugin.Name}";
                    var subPath = $@"{shellPath}\{subKey}";

                    using (var key = Registry.CurrentUser.CreateSubKey(subPath))
                    {
                        key.SetValue("", plugin.GetLocalizedTitle());

                        // Set icon if available
                        var iconPath = GetPluginIconPath(plugin, exePath);
                        if (!string.IsNullOrEmpty(iconPath))
                            key.SetValue("Icon", iconPath);
                    }

                    // Determine the path variable based on registry root
                    var pathVar = root.Contains("Background") ? "%V" : "%1";
                    if (root.Contains("Directory") && !root.Contains("Background"))
                        pathVar = "%1";

                    var commandPath = $@"{subPath}\command";
                    using (var key = Registry.CurrentUser.CreateSubKey(commandPath))
                    {
                        key.SetValue("", $"\"{exePath}\" --exec {plugin.Name} --path \"{pathVar}\"");
                    }
                }
            }

            // Save registered path
            AppConfig.Instance.RegisteredPath = exePath;
            AppConfig.Instance.Save();
        }

        public void Uninstall()
        {
            foreach (var root in RegistryRoots)
            {
                var menuPath = $@"{root}\{MenuKey}";
                try
                {
                    Registry.CurrentUser.DeleteSubKeyTree(menuPath, false);
                }
                catch { }
            }

            AppConfig.Instance.RegisteredPath = null;
            AppConfig.Instance.Save();
        }

        public bool IsInstalled()
        {
            var menuPath = $@"{RegistryRoots[0]}\{MenuKey}";
            using (var key = Registry.CurrentUser.OpenSubKey(menuPath))
            {
                return key != null;
            }
        }

        private string GetPluginIconPath(PluginInfo plugin, string exePath)
        {
            if (!string.IsNullOrEmpty(plugin.Icon) && !string.IsNullOrEmpty(plugin.PluginDir))
            {
                var iconFullPath = System.IO.Path.Combine(plugin.PluginDir, plugin.Icon);
                if (System.IO.File.Exists(iconFullPath))
                    return iconFullPath;
            }
            return null;
        }

        public static string[] GetRegistryRoots() => RegistryRoots;
        public static string GetMenuKey() => MenuKey;
    }
}
