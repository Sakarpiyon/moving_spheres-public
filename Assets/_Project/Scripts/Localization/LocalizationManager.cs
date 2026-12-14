using System.Collections.Generic;
using MovingShpheres.Core;
using MovingShpheres.Save;

namespace MovingShpheres.Localization
{
    public sealed class LocalizationManager
    {
        private readonly ISaveService saveService;
        private readonly Dictionary<string, Dictionary<string, string>> tables = new Dictionary<string, Dictionary<string, string>>();

        public LocalizationManager(ISaveService saveService)
        {
            this.saveService = saveService;
            RegisterFallbackTables();
        }

        public string CurrentLanguage
        {
            get { return saveService != null ? saveService.Data.selectedLanguage : AppConstants.DefaultLanguage; }
        }

        public string Get(string key)
        {
            Dictionary<string, string> table;
            string value;

            if (tables.TryGetValue(CurrentLanguage, out table) && table.TryGetValue(key, out value))
            {
                return value;
            }

            if (tables.TryGetValue("en", out table) && table.TryGetValue(key, out value))
            {
                return value;
            }

            return key;
        }

        public void SetLanguage(string languageCode)
        {
            if (saveService == null)
            {
                return;
            }

            saveService.Data.selectedLanguage = languageCode;
            saveService.Save();
        }

        private void RegisterFallbackTables()
        {
            tables["tr"] = new Dictionary<string, string>
            {
                { "app.title", "Moving Shpheres" },
                { "menu.start", "Başla" },
                { "experience.reset", "Sıfırla" },
                { "experience.mode", "Mod" },
                { "debug.speed", "Hız" },
                { "debug.angular_velocity", "Açısal Hız" },
                { "debug.mass", "Kütle" },
                { "about.text", "Moving Shpheres rahatlatıcı bir fizik deneyimidir." },
                { "privacy.text", "MVP aşamasında gereksiz izin, reklam veya backend kullanılmaz." }
            };

            tables["en"] = new Dictionary<string, string>
            {
                { "app.title", "Moving Shpheres" },
                { "menu.start", "Start" },
                { "experience.reset", "Reset" },
                { "experience.mode", "Mode" },
                { "debug.speed", "Speed" },
                { "debug.angular_velocity", "Angular Velocity" },
                { "debug.mass", "Mass" },
                { "about.text", "Moving Shpheres is a calming physics experience." },
                { "privacy.text", "The MVP does not use unnecessary permissions, ads, or backend services." }
            };
        }
    }
}
