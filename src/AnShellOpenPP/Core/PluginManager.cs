using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AnShellOpenPP.Core
{
    public class PluginManager
    {
        private List<PluginInfo> _plugins = new List<PluginInfo>();
        private readonly string _pluginsDir;

        public IReadOnlyList<PluginInfo> Plugins => _plugins;

        public PluginManager()
        {
            var exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            _pluginsDir = Path.Combine(exeDir, "plugins");
        }

        public void LoadPlugins()
        {
            _plugins.Clear();
            if (!Directory.Exists(_pluginsDir))
                return;

            foreach (var dir in Directory.GetDirectories(_pluginsDir))
            {
                var pluginFile = Path.Combine(dir, "plugin.json");
                if (!File.Exists(pluginFile))
                    continue;

                try
                {
                    var json = File.ReadAllText(pluginFile);
                    var plugin = JsonConvert.DeserializeObject<PluginInfo>(json);
                    if (plugin != null && !string.IsNullOrEmpty(plugin.Name))
                    {
                        plugin.PluginDir = dir;
                        // Set default context if missing
                        if (plugin.Context == null)
                            plugin.Context = new PluginContext();
                        if (plugin.Action == null)
                            plugin.Action = new PluginAction { Type = "built-in" };
                        // Check disabled state
                        plugin.Enabled = !AppConfig.Instance.DisabledPlugins.Contains(plugin.Name);
                        _plugins.Add(plugin);
                    }
                }
                catch
                {
                    // Skip invalid plugins
                }
            }

            ApplyOrder();
        }

        private void ApplyOrder()
        {
            var order = AppConfig.Instance.PluginOrder;
            if (order == null || order.Count == 0)
            {
                _plugins = _plugins.OrderBy(p => p.Name).ToList();
                return;
            }

            var ordered = new List<PluginInfo>();
            foreach (var name in order)
            {
                var plugin = _plugins.FirstOrDefault(p => p.Name == name);
                if (plugin != null)
                    ordered.Add(plugin);
            }
            // Add remaining unordered plugins
            foreach (var plugin in _plugins.OrderBy(p => p.Name))
            {
                if (!ordered.Contains(plugin))
                    ordered.Add(plugin);
            }
            _plugins = ordered;
        }

        public void SaveOrder()
        {
            AppConfig.Instance.PluginOrder = _plugins.Select(p => p.Name).ToList();
            AppConfig.Instance.Save();
        }

        public void SetEnabled(string pluginName, bool enabled)
        {
            var plugin = _plugins.FirstOrDefault(p => p.Name == pluginName);
            if (plugin != null)
                plugin.Enabled = enabled;

            if (enabled)
                AppConfig.Instance.DisabledPlugins.Remove(pluginName);
            else if (!AppConfig.Instance.DisabledPlugins.Contains(pluginName))
                AppConfig.Instance.DisabledPlugins.Add(pluginName);
            AppConfig.Instance.Save();
        }

        public void MoveUp(int index)
        {
            if (index <= 0 || index >= _plugins.Count) return;
            var temp = _plugins[index];
            _plugins[index] = _plugins[index - 1];
            _plugins[index - 1] = temp;
        }

        public void MoveDown(int index)
        {
            if (index < 0 || index >= _plugins.Count - 1) return;
            var temp = _plugins[index];
            _plugins[index] = _plugins[index + 1];
            _plugins[index + 1] = temp;
        }

        public PluginInfo GetPlugin(string name)
        {
            return _plugins.FirstOrDefault(p => p.Name == name);
        }

        public void AddCustomPlugin(PluginInfo plugin)
        {
            var dir = Path.Combine(_pluginsDir, plugin.Name);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            plugin.PluginDir = dir;
            var json = JsonConvert.SerializeObject(plugin, Formatting.Indented);
            File.WriteAllText(Path.Combine(dir, "plugin.json"), json);
            _plugins.Add(plugin);
        }

        public void UpdatePlugin(PluginInfo plugin)
        {
            if (string.IsNullOrEmpty(plugin.PluginDir)) return;
            var json = JsonConvert.SerializeObject(plugin, Formatting.Indented);
            File.WriteAllText(Path.Combine(plugin.PluginDir, "plugin.json"), json);
        }

        public void DeletePlugin(PluginInfo plugin)
        {
            if (plugin.Action?.Type == "built-in") return;
            if (!string.IsNullOrEmpty(plugin.PluginDir) && Directory.Exists(plugin.PluginDir))
                Directory.Delete(plugin.PluginDir, true);
            _plugins.Remove(plugin);
        }

        public string PluginsDirectory => _pluginsDir;

        public IEnumerable<PluginInfo> GetEnabledPlugins()
        {
            return _plugins.Where(p => p.Enabled);
        }
    }
}
