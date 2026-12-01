using System;
using System.IO;
using System.Xml.Serialization;

namespace client.Classes
{
    public class AppSettings
    {
        public bool CheckUpdatesOnStartup { get; set; } = true;
        public string ConfiguratorTheme { get; set; } = "Dark";
        public int CardClickAction { get; set; } = 0;
        public bool DefaultAllowOpenAll { get; set; } = false;
        public bool DefaultActivateRunningWindow { get; set; } = false;
        public bool DefaultShowLabels { get; set; } = false;
        public int DefaultIconSizeMode { get; set; } = 1;

        [XmlIgnore]
        public bool IsLightTheme => string.Equals(ConfiguratorTheme, "Light", StringComparison.OrdinalIgnoreCase);

        private static AppSettings current;

        [XmlIgnore]
        public static AppSettings Current
        {
            get
            {
                if (current == null)
                    current = Load();
                return current;
            }
        }

        private static string SettingsFilePath => Path.Combine(MainPath.path, "config", "settings.xml");

        public static AppSettings Load()
        {
            try
            {
                string path = SettingsFilePath;
                if (File.Exists(path))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                    using (FileStream fs = File.OpenRead(path))
                    {
                        if (serializer.Deserialize(fs) is AppSettings loaded)
                        {
                            current = loaded;
                            return current;
                        }
                    }
                }
            }
            catch
            {
                // Fall back to default settings if settings.xml is unreadable or corrupted
            }

            current = new AppSettings();
            return current;
        }

        public void Save()
        {
            string configDir = Path.Combine(MainPath.path, "config");
            if (!Directory.Exists(configDir))
                Directory.CreateDirectory(configDir);

            XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
            using (FileStream fs = File.Create(SettingsFilePath))
            {
                serializer.Serialize(fs, this);
            }

            current = this;
        }
    }
}
