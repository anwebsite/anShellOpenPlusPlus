using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace AnShellOpenPP.I18n
{
    public static class Lang
    {
        private static Dictionary<string, string> _strings = new Dictionary<string, string>();
        private static string _currentLang;

        public static string CurrentLanguage => _currentLang;

        public static void Init(string preferredLang = null)
        {
            if (!string.IsNullOrEmpty(preferredLang))
            {
                _currentLang = preferredLang;
            }
            else
            {
                var culture = CultureInfo.CurrentUICulture.Name;
                _currentLang = culture.StartsWith("zh") ? "zh-CN" : "en-US";
            }
            LoadLanguage(_currentLang);
        }

        public static void SwitchLanguage(string lang)
        {
            _currentLang = lang;
            LoadLanguage(lang);
        }

        public static string Get(string key)
        {
            return _strings.TryGetValue(key, out var value) ? value : key;
        }

        public static string Get(string key, params object[] args)
        {
            var template = Get(key);
            try { return string.Format(template, args); }
            catch { return template; }
        }

        private static void LoadLanguage(string lang)
        {
            var resourceName = $"AnShellOpenPP.I18n.{lang}.json";
            var assembly = Assembly.GetExecutingAssembly();
            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    // Fallback to en-US
                    if (lang != "en-US")
                    {
                        LoadLanguage("en-US");
                        return;
                    }
                    _strings = new Dictionary<string, string>();
                    return;
                }
                using (var reader = new StreamReader(stream))
                {
                    var json = reader.ReadToEnd();
                    _strings = JsonConvert.DeserializeObject<Dictionary<string, string>>(json)
                               ?? new Dictionary<string, string>();
                }
            }
        }

        public static string[] SupportedLanguages => new[] { "zh-CN", "en-US" };

        public static string GetLanguageDisplayName(string lang)
        {
            switch (lang)
            {
                case "zh-CN": return "中文";
                case "en-US": return "English";
                default: return lang;
            }
        }
    }
}
