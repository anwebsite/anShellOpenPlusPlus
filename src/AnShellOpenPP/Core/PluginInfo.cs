using System.Collections.Generic;
using Newtonsoft.Json;

namespace AnShellOpenPP.Core
{
    public class PluginInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("title_en")]
        public string TitleEn { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("author")]
        public string Author { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }

        [JsonProperty("context")]
        public PluginContext Context { get; set; }

        [JsonProperty("action")]
        public PluginAction Action { get; set; }

        // Runtime state — not persisted in plugin.json
        [JsonIgnore]
        public bool Enabled { get; set; } = true;

        [JsonIgnore]
        public string PluginDir { get; set; }

        public string GetLocalizedTitle()
        {
            if (I18n.Lang.CurrentLanguage != null && I18n.Lang.CurrentLanguage.StartsWith("zh"))
                return Title;
            return TitleEn ?? Title;
        }
    }

    public class PluginContext
    {
        [JsonProperty("targets", ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public List<string> Targets { get; set; } = new List<string> { "file", "folder" };

        [JsonProperty("extensions", ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public List<string> Extensions { get; set; } = new List<string> { "*" };
    }

    public class PluginAction
    {
        [JsonProperty("type")]
        public string Type { get; set; } // "built-in" or "command"

        [JsonProperty("handler")]
        public string Handler { get; set; } // For built-in type

        [JsonProperty("program")]
        public string Program { get; set; } // For command type

        [JsonProperty("arguments")]
        public string Arguments { get; set; } // For command type

        [JsonProperty("workingDirectory")]
        public string WorkingDirectory { get; set; } // For command type
    }
}
