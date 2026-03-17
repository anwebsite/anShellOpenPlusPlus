using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace AnShellOpenPP.Core
{
    public class AppConfig
    {
        public string RegisteredPath { get; set; }
        public List<string> PluginOrder { get; set; } = new List<string>();
        public List<string> DisabledPlugins { get; set; } = new List<string>();
        public string Language { get; set; }
        public bool ConfirmReregister { get; set; } = false;
        public bool EnableLog { get; set; } = false;

        [JsonIgnore]
        private string _filePath;

        private static AppConfig _instance;

        public static AppConfig Instance
        {
            get
            {
                if (_instance == null)
                    Load();
                return _instance;
            }
        }

        public static string ConfigFilePath
        {
            get
            {
                var exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                return Path.Combine(exeDir, "config.json");
            }
        }

        public static void Load()
        {
            var path = ConfigFilePath;
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    _instance = JsonConvert.DeserializeObject<AppConfig>(json) ?? new AppConfig();
                }
                catch
                {
                    _instance = new AppConfig();
                }
            }
            else
            {
                _instance = new AppConfig();
            }
            _instance._filePath = path;
        }

        public void Save()
        {
            if (string.IsNullOrEmpty(_filePath))
                _filePath = ConfigFilePath;
            var json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
    }
}
