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

        // .lnk-specific plugins register here to receive the .lnk path (not resolved target)
        private const string LnkRoot = @"Software\Classes\lnkfile\shell";

        private static bool IsLnkOnlyPlugin(PluginInfo plugin)
        {
            if (plugin.Context?.Extensions == null) return false;
            return plugin.Context.Extensions.Count == 1
                && plugin.Context.Extensions[0].Equals(".lnk", StringComparison.OrdinalIgnoreCase);
        }

        public void Install(IEnumerable<PluginInfo> plugins, string exePath)
        {
            var pluginList = plugins.ToList();
            var generalPlugins = pluginList.Where(p => !IsLnkOnlyPlugin(p)).ToList();
            var lnkPlugins = pluginList.Where(p => IsLnkOnlyPlugin(p)).ToList();

            Logger.Log($"Install: total={pluginList.Count}, general={generalPlugins.Count}, lnk={lnkPlugins.Count}");
            foreach (var p in pluginList)
            {
                var exts = p.Context?.Extensions != null ? string.Join(",", p.Context.Extensions) : "null";
                Logger.Log($"  plugin={p.Name}, extensions=[{exts}], isLnkOnly={IsLnkOnlyPlugin(p)}");
            }

            // Register general plugins under *\shell, Directory\shell, Directory\Background\shell
            foreach (var root in RegistryRoots)
            {
                var menuPath = $@"{root}\{MenuKey}";

                // Clean up old entries first
                try { Registry.CurrentUser.DeleteSubKeyTree(menuPath, false); }
                catch { }

                using (var key = Registry.CurrentUser.CreateSubKey(menuPath))
                {
                    key.SetValue("MUIVerb", Lang.Get("menu_parent_title"));
                    key.SetValue("Icon", exePath);
                    key.SetValue("SubCommands", "");
                }

                var shellPath = $@"{menuPath}\shell";
                for (int i = 0; i < generalPlugins.Count; i++)
                {
                    var plugin = generalPlugins[i];
                    var subKey = $"{i:D3}_{plugin.Name}";
                    var subPath = $@"{shellPath}\{subKey}";

                    using (var key = Registry.CurrentUser.CreateSubKey(subPath))
                    {
                        key.SetValue("", plugin.GetLocalizedTitle());
                        var iconPath = GetPluginIconPath(plugin, exePath);
                        if (!string.IsNullOrEmpty(iconPath))
                            key.SetValue("Icon", iconPath);
                    }

                    var commandPath = $@"{subPath}\command";
                    using (var key = Registry.CurrentUser.CreateSubKey(commandPath))
                    {
                        // Quote the path variable to handle paths with spaces/Chinese characters
                        // Using %V for background, %L for files/folders (long path format)
                        string pathVar = root.Contains("Background") ? "%V" : "%L";
                        key.SetValue("", $"\"{exePath}\" --exec {plugin.Name} --path \"{pathVar}\"");
                    }
                }

                // Separator + "Open An Shell Open++"
                var openIdx = generalPlugins.Count;
                var openSettingsPath = $@"{shellPath}\{openIdx:D3}_open-settings";
                using (var key = Registry.CurrentUser.CreateSubKey(openSettingsPath))
                {
                    key.SetValue("", Lang.Get("menu_open_settings"));
                    key.SetValue("Icon", exePath);
                    key.SetValue("CommandFlags", 0x20, RegistryValueKind.DWord);
                }
                using (var key = Registry.CurrentUser.CreateSubKey($@"{openSettingsPath}\command"))
                {
                    key.SetValue("", $"\"{exePath}\"");
                }
            }

            // Register under lnkfile\shell: all general plugins + .lnk-specific plugins
            CleanupStaleLnkEntries();

            var lnkAllPlugins = new List<PluginInfo>();
            lnkAllPlugins.AddRange(generalPlugins);
            lnkAllPlugins.AddRange(lnkPlugins);

            {
                var lnkMenuPath = $@"{LnkRoot}\{MenuKey}";
                try { Registry.CurrentUser.DeleteSubKeyTree(lnkMenuPath, false); }
                catch { }

                using (var key = Registry.CurrentUser.CreateSubKey(lnkMenuPath))
                {
                    key.SetValue("MUIVerb", Lang.Get("menu_parent_title"));
                    key.SetValue("Icon", exePath);
                    key.SetValue("SubCommands", "");
                }

                var lnkShellPath = $@"{lnkMenuPath}\shell";
                for (int i = 0; i < lnkAllPlugins.Count; i++)
                {
                    var plugin = lnkAllPlugins[i];
                    var subKey = $"{i:D3}_{plugin.Name}";
                    var subPath = $@"{lnkShellPath}\{subKey}";

                    using (var key = Registry.CurrentUser.CreateSubKey(subPath))
                    {
                        key.SetValue("", plugin.GetLocalizedTitle());
                        var iconPath = GetPluginIconPath(plugin, exePath);
                        if (!string.IsNullOrEmpty(iconPath))
                            key.SetValue("Icon", iconPath);

                        // Add separator before first .lnk plugin
                        if (lnkPlugins.Count > 0 && plugin == lnkPlugins[0])
                            key.SetValue("CommandFlags", 0x20, RegistryValueKind.DWord);
                    }
                    using (var key = Registry.CurrentUser.CreateSubKey($@"{subPath}\command"))
                    {
                        key.SetValue("", $"\"{exePath}\" --exec {plugin.Name} --path \"%L\"");
                    }
                }

                // Separator + "Open An Shell Open++"
                var lnkOpenPath = $@"{lnkShellPath}\{lnkAllPlugins.Count:D3}_open-settings";
                using (var key = Registry.CurrentUser.CreateSubKey(lnkOpenPath))
                {
                    key.SetValue("", Lang.Get("menu_open_settings"));
                    key.SetValue("Icon", exePath);
                    key.SetValue("CommandFlags", 0x20, RegistryValueKind.DWord);
                }
                using (var key = Registry.CurrentUser.CreateSubKey($@"{lnkOpenPath}\command"))
                {
                    key.SetValue("", $"\"{exePath}\"");
                }
            }

            AppConfig.Instance.RegisteredPath = exePath;
            AppConfig.Instance.Save();
        }

        public void Uninstall()
        {
            foreach (var root in RegistryRoots)
            {
                var menuPath = $@"{root}\{MenuKey}";
                try { Registry.CurrentUser.DeleteSubKeyTree(menuPath, false); }
                catch { }
            }

            // Clean up lnkfile cascading menu
            try { Registry.CurrentUser.DeleteSubKeyTree($@"{LnkRoot}\{MenuKey}", false); }
            catch { }
            // Clean up any stale standalone entries
            CleanupStaleLnkEntries();

            AppConfig.Instance.RegisteredPath = null;
            AppConfig.Instance.Save();
        }

        private void CleanupStaleLnkEntries()
        {
            try
            {
                using (var lnkShell = Registry.CurrentUser.OpenSubKey(LnkRoot))
                {
                    if (lnkShell == null) return;
                    foreach (var name in lnkShell.GetSubKeyNames())
                    {
                        if (name.StartsWith(MenuKey + "_"))
                        {
                            try { Registry.CurrentUser.DeleteSubKeyTree($@"{LnkRoot}\{name}", false); }
                            catch { }
                        }
                    }
                }
            }
            catch { }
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
