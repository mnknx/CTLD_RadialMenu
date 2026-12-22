using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace CitadelRadialMenu.Config
{
    public static class ConfigStore
    {
        private static RadialConfig _current;

        public static event Action Changed;

        public static RadialConfig Current
        {
            get
            {
                if (_current == null) Load();
                return _current;
            }
        }

        private static string ConfigsRoot =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mount and Blade II Bannerlord", "Configs");

        public static string ConfigFolder => Path.Combine(ConfigsRoot, "CTLD_RadialMenu");

        private static string OldConfigFile => Path.Combine(ConfigsRoot, "CitadelRadialMenu", "config.xml");

        public static string ConfigFile => Path.Combine(ConfigFolder, "config.xml");

        public static void Load()
        {
            RadialConfig loaded = null;
            try
            {
                if (!File.Exists(ConfigFile) && File.Exists(OldConfigFile))
                {
                    Directory.CreateDirectory(ConfigFolder);
                    File.Copy(OldConfigFile, ConfigFile);
                }
                if (File.Exists(ConfigFile)) loaded = ConfigXml.Read(XDocument.Load(ConfigFile));
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] config.xml could not be read, defaults are used: " + e.Message);
                TryBackupBroken();
            }
            _current = loaded ?? CreateDefault();
            _current.Normalize();
            if (loaded == null) Save(_current);
            EnsureFolders();
        }

        public static string Export(RadialConfig config) => ConfigXml.Write(config).Root?.ToString() ?? "";

        public static RadialConfig Import(string xml) => ConfigXml.Read(XDocument.Parse(xml));

        public static void Save(RadialConfig config)
        {
            if (config == null) return;
            config.Normalize();
            try
            {
                EnsureFolders();
                string temp = ConfigFile + ".tmp";
                ConfigXml.Write(config).Save(temp);
                if (File.Exists(ConfigFile)) File.Delete(ConfigFile);
                File.Move(temp, ConfigFile);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] config.xml could not be saved: " + e.Message);
            }
            _current = config;
            Changed?.Invoke();
        }

        public static RadialConfig Clone(RadialConfig config)
        {
            return ConfigXml.Read(ConfigXml.Write(config));
        }

        public static void EnsureFolders()
        {
            try
            {
                Directory.CreateDirectory(ConfigFolder);
            }
            catch (Exception)
            {
            }
        }

        private static void TryBackupBroken()
        {
            try
            {
                if (File.Exists(ConfigFile)) File.Copy(ConfigFile, ConfigFile + ".broken", true);
            }
            catch (Exception)
            {
            }
        }

        public static RadialConfig CreateDefault()
        {
            var config = new RadialConfig();

            var phrases = new WheelConfig { Name = "Phrases", Key = InputKey.Invalid, SlotCount = 6 };
            phrases.Slots = new List<SlotConfig>
            {
                Chat("Yes", "check", "Yes!", ChatChannel.Team),
                Chat("No", "cross", "No!", ChatChannel.Team),
                Chat("Thanks", "heart", "Thank you!", ChatChannel.Team),
                Chat("Sorry", "back", "Sorry!", ChatChannel.Team),
                Chat("Good game", "crown", "Good game, everyone!", ChatChannel.All),
                Chat("Well played", "star", "Well played!", ChatChannel.All)
            };

            var orders = new WheelConfig { Name = "Orders", Key = InputKey.Invalid, SlotCount = 8 };
            orders.Slots = new List<SlotConfig>
            {
                Order("Charge", "sword", "charge"),
                Order("Follow me", "flag", "follow"),
                Order("Hold here", "shield", "hold"),
                Order("Advance", "up", "advance"),
                Order("Fall back", "down", "fall_back"),
                Order("Shield wall", "crown", "shield_wall"),
                Order("Fire at will", "bow", "fire_at_will"),
                Order("Hold fire", "cross", "hold_fire")
            };

            var main = new WheelConfig { Name = "Citadel", Key = InputKey.B, Mode = OpenMode.Toggle, SlotCount = 8 };
            main.Slots = new List<SlotConfig>
            {
                Chat("Hello", "chat", "Hello!", ChatChannel.All),
                Chat("Follow me", "flag", "Follow me!", ChatChannel.Team),
                Chat("Need help", "shield", "I need help here!", ChatChannel.Team),
                Chat("Charge", "sword", "Charge!", ChatChannel.Team),
                new SlotConfig { Label = "Walk / run", Icon = "horse", Action = SlotAction.Keys, Steps = { new KeyStep { Keys = "CapsLock" } } },
                new SlotConfig { Label = "Phrases", Icon = "music", Action = SlotAction.OpenWheel, TargetWheel = phrases.Id },
                new SlotConfig { Label = "Orders", Icon = "horn", Action = SlotAction.OpenWheel, TargetWheel = orders.Id },
                new SlotConfig { Label = "Battle info", Icon = "eye", Action = SlotAction.Function, Function = GameFunction.ShowInfo }
            };

            config.Wheels.Add(main);
            config.Wheels.Add(phrases);
            config.Wheels.Add(orders);
            config.Normalize();
            return config;
        }

        private static SlotConfig Order(string label, string icon, string order)
        {
            return new SlotConfig { Label = label, Icon = icon, Action = SlotAction.Order, Order = order, OrderTarget = OrderTarget.All };
        }

        private static SlotConfig Chat(string label, string icon, string text, ChatChannel channel)
        {
            return new SlotConfig { Label = label, Icon = icon, Action = SlotAction.Chat, ChatText = text, ChatChannel = channel };
        }
    }
}
