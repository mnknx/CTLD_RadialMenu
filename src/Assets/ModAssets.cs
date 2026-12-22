using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace CitadelRadialMenu.Assets
{
    public sealed class SliceBox
    {
        public int X, Y, Width, Height;
    }

    public sealed class IconSet
    {
        public IconSet(string id, string name, IReadOnlyList<string> sprites)
        {
            Id = id;
            Name = name;
            Sprites = sprites;
        }

        public string Id { get; }

        public string Name { get; }

        public IReadOnlyList<string> Sprites { get; }
    }

    public static class ModAssets
    {
        public const float DesignSize = 440f;
        public const float OuterRadius = 220f;
        public const float InnerRadius = 80f;
        public const float CenterSize = 144f;
        public const string IconPrefix = "crm_icon_";

        private static readonly Dictionary<int, SliceBox[]> Layouts = new Dictionary<int, SliceBox[]>();
        private static List<IconSet> _iconSets;

        private static readonly (string Id, string Name, string Prefix)[] NativeSets =
        {
            ("orders", "Orders", "Order\\ItemIconsRound\\"),
            ("formations", "Formations", "Order\\FormationTypeIcons\\"),
            ("troops", "Troops", "MPHud\\TroopIcons\\"),
            ("trooptypes", "Troop types", "General\\TroopTypeIcons\\"),
            ("equipment", "Equipment", "General\\EquipmentIcons\\"),
            ("items", "Items", "StdAssets\\ItemIcons\\"),
            ("weapons", "Weapon traits", "General\\WeaponIcons\\"),
            ("general", "General", "General\\Icons\\"),
            ("mission", "Mission", "General\\Mission\\"),
            ("skills", "Skills", "SPGeneral\\Skills\\")
        };

        private static readonly string[] SkippedSuffixes = { "_selected", "_small", "_tiny", "_24x24", "_Outline", "_disabled", "_hover" };

        public static string WheelSprite(int slots, string part) => "crm_w" + slots.ToString(CultureInfo.InvariantCulture) + "_" + part;

        public static string BackgroundSprite => "crm_bg";

        public static string CenterSprite(string part) => "crm_" + part;

        public static string BuiltIn(string name) => IconPrefix + name;

        public static SliceBox[] Layout(int slots)
        {
            if (Layouts.TryGetValue(slots, out SliceBox[] boxes)) return boxes;
            boxes = new SliceBox[slots];
            if (WheelLayouts.Boxes.TryGetValue(slots, out int[] data))
                for (int i = 0; i < slots && i * 4 + 3 < data.Length; i++)
                    boxes[i] = new SliceBox { X = data[i * 4], Y = data[i * 4 + 1], Width = data[i * 4 + 2], Height = data[i * 4 + 3] };
            for (int i = 0; i < slots; i++)
                if (boxes[i] == null) boxes[i] = new SliceBox();
            Layouts[slots] = boxes;
            return boxes;
        }

        public static string IconSprite(string icon)
        {
            if (string.IsNullOrEmpty(icon)) return "";
            string name = Normalize(icon);
            SpriteData data = UIResourceManager.SpriteData;
            if (data == null || !data.Sprites.TryGetValue(name, out Sprite sprite) || sprite == null) return "";
            EnsureLoaded(sprite);
            return name;
        }

        public static string Normalize(string icon)
        {
            if (string.IsNullOrEmpty(icon)) return "";
            if (icon.IndexOf('\\') >= 0 || icon.StartsWith("crm_", StringComparison.Ordinal)) return icon;
            return IconPrefix + icon;
        }

        private static void EnsureLoaded(Sprite sprite)
        {
            try
            {
                if (sprite is SpriteGeneric generic && generic.SpritePart?.Category != null && !generic.SpritePart.Category.IsLoaded)
                    UIResourceManager.LoadSpriteCategory(generic.SpritePart.Category.Name);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Sprite category could not be loaded: " + e.Message);
            }
        }

        public static IReadOnlyList<IconSet> IconSets
        {
            get
            {
                if (_iconSets == null) BuildIconSets();
                return _iconSets;
            }
        }

        private static void BuildIconSets()
        {
            var sets = new List<IconSet>
            {
                new IconSet("citadel", "Citadel", WheelLayouts.BuiltInIcons.Select(BuiltIn).ToList())
            };
            SpriteData data = UIResourceManager.SpriteData;
            if (data != null)
            {
                foreach ((string id, string name, string prefix) in NativeSets)
                {
                    var list = new List<string>();
                    foreach (KeyValuePair<string, Sprite> pair in data.Sprites)
                    {
                        string key = pair.Key;
                        if (!key.StartsWith(prefix, StringComparison.Ordinal) || key.IndexOf('\\', prefix.Length) >= 0) continue;
                        if (SkippedSuffixes.Any(s => key.EndsWith(s, StringComparison.OrdinalIgnoreCase))) continue;
                        Sprite s = pair.Value;
                        if (s == null || s.Width < 16 || s.Width > 200 || s.Height < 16) continue;
                        float ratio = s.Width / (float)s.Height;
                        if (ratio < 0.7f || ratio > 1.45f) continue;
                        list.Add(key);
                    }
                    list.Sort(StringComparer.OrdinalIgnoreCase);
                    if (list.Count > 0) sets.Add(new IconSet(id, name, list));
                }
            }
            _iconSets = sets;
        }

        public static int SetIndexOf(string icon)
        {
            string name = Normalize(icon);
            IReadOnlyList<IconSet> sets = IconSets;
            for (int i = 0; i < sets.Count; i++)
                if (sets[i].Sprites.Contains(name)) return i;
            return 0;
        }

        public static Color ParseColor(string hex, Color fallback)
        {
            if (string.IsNullOrEmpty(hex)) return fallback;
            string h = hex.TrimStart('#');
            if (h.Length == 6) h += "FF";
            if (h.Length != 8 || !uint.TryParse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint v)) return fallback;
            return new Color(((v >> 24) & 0xFF) / 255f, ((v >> 16) & 0xFF) / 255f, ((v >> 8) & 0xFF) / 255f, (v & 0xFF) / 255f);
        }
    }
}
