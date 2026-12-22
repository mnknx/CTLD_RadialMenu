using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;

namespace CitadelRadialMenu.Config
{
    public enum KeyModifier
    {
        None,
        Ctrl,
        Shift,
        Alt
    }

    public enum OpenMode
    {
        Toggle,
        Hold
    }

    public enum Availability
    {
        Always,
        OnFoot,
        Mounted
    }

    public enum SlotAction
    {
        None,
        Keys,
        Chat,
        OpenWheel,
        Order,
        Console,
        Function
    }

    public enum OrderTarget
    {
        All = -1,
        Infantry = 0,
        Ranged = 1,
        Cavalry = 2,
        HorseArcher = 3,
        Skirmisher = 4,
        HeavyInfantry = 5,
        LightCavalry = 6,
        HeavyCavalry = 7
    }

    public enum GameFunction
    {
        SlowMotion,
        HealSelf,
        HealMount,
        HealTroops,
        ShowInfo
    }

    public enum ChatChannel
    {
        All,
        Team
    }

    public sealed class RadialConfig
    {
        public const int CurrentVersion = 1;
        public const int MaxWheels = 12;

        public int Version { get; set; } = CurrentVersion;

        public GeneralSettings General { get; set; } = new GeneralSettings();

        public AppearanceSettings Appearance { get; set; } = new AppearanceSettings();

        public List<WheelConfig> Wheels { get; set; } = new List<WheelConfig>();

        public WheelConfig FindWheel(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (WheelConfig w in Wheels)
                if (w.Id == id) return w;
            return null;
        }

        public void Normalize()
        {
            General = General ?? new GeneralSettings();
            Appearance = Appearance ?? new AppearanceSettings();
            General.Normalize();
            Appearance.Normalize();
            Wheels = Wheels ?? new List<WheelConfig>();
            if (Wheels.Count > MaxWheels) Wheels.RemoveRange(MaxWheels, Wheels.Count - MaxWheels);
            var seen = new HashSet<string>();
            foreach (WheelConfig w in Wheels)
            {
                if (string.IsNullOrEmpty(w.Id) || !seen.Add(w.Id))
                {
                    w.Id = WheelConfig.NewId();
                    seen.Add(w.Id);
                }
                w.Normalize();
            }
        }
    }

    public sealed class GeneralSettings
    {
        public InputKey EditorKey { get; set; } = InputKey.F10;

        public KeyModifier EditorModifier { get; set; } = KeyModifier.None;

        public float ActionDelay { get; set; } = 0.05f;

        public bool CloseOnDeath { get; set; } = true;

        public bool PlaySounds { get; set; } = true;

        public bool ShowStartMessage { get; set; } = true;

        public void Normalize()
        {
            ActionDelay = Clamp(ActionDelay, 0f, 1f);
        }

        internal static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;

        internal static int Clamp(int v, int min, int max) => v < min ? min : v > max ? max : v;
    }

    public sealed class AppearanceSettings
    {
        public float Scale { get; set; } = 1f;

        public float Opacity { get; set; } = 0.95f;

        public float DimBackground { get; set; } = 0.35f;

        public string HighlightColor { get; set; } = "#A3231EFF";

        public string AccentColor { get; set; } = "#CDA860FF";

        public string IconColor { get; set; } = "#FFFFFFFF";

        public bool ShowLabels { get; set; } = true;

        public bool ShowTitle { get; set; } = true;

        public bool ShowHelp { get; set; } = true;

        public void Normalize()
        {
            Scale = GeneralSettings.Clamp(Scale, 0.6f, 1.6f);
            Opacity = GeneralSettings.Clamp(Opacity, 0.3f, 1f);
            DimBackground = GeneralSettings.Clamp(DimBackground, 0f, 0.9f);
            if (string.IsNullOrEmpty(HighlightColor)) HighlightColor = "#A3231EFF";
            if (string.IsNullOrEmpty(AccentColor)) AccentColor = "#CDA860FF";
            if (string.IsNullOrEmpty(IconColor)) IconColor = "#FFFFFFFF";
        }
    }

    public sealed class WheelConfig
    {
        public const int MinSlots = 4;
        public const int MaxSlots = 12;

        public string Id { get; set; } = NewId();

        public string Name { get; set; } = "Wheel";

        public InputKey Key { get; set; } = InputKey.Invalid;

        public KeyModifier Modifier { get; set; } = KeyModifier.None;

        public OpenMode Mode { get; set; } = OpenMode.Toggle;

        public Availability Availability { get; set; } = Availability.Always;

        public bool Enabled { get; set; } = true;

        public int SlotCount { get; set; } = 8;

        public List<SlotConfig> Slots { get; set; } = new List<SlotConfig>();

        public static string NewId() => Guid.NewGuid().ToString("N").Substring(0, 8);

        public bool HasKey => Key != InputKey.Invalid;

        public void Normalize()
        {
            Name = Name ?? "";
            SlotCount = GeneralSettings.Clamp(SlotCount, MinSlots, MaxSlots);
            Slots = Slots ?? new List<SlotConfig>();
            while (Slots.Count < MaxSlots) Slots.Add(new SlotConfig());
            if (Slots.Count > MaxSlots) Slots.RemoveRange(MaxSlots, Slots.Count - MaxSlots);
            foreach (SlotConfig s in Slots) s.Normalize();
        }
    }

    public sealed class SlotConfig
    {
        public const int MaxSteps = 8;

        public string Label { get; set; } = "";

        public string Icon { get; set; } = "";

        public string IconColor { get; set; } = "";

        public SlotAction Action { get; set; } = SlotAction.None;

        public List<KeyStep> Steps { get; set; } = new List<KeyStep>();

        public int Repeat { get; set; } = 1;

        public string ChatText { get; set; } = "";

        public ChatChannel ChatChannel { get; set; } = ChatChannel.All;

        public string TargetWheel { get; set; } = "";

        public string Order { get; set; } = "charge";

        public OrderTarget OrderTarget { get; set; } = OrderTarget.All;

        public string ConsoleCommand { get; set; } = "";

        public bool ShowResult { get; set; } = true;

        public GameFunction Function { get; set; } = GameFunction.SlowMotion;

        public bool IsEmpty => Action == SlotAction.None && string.IsNullOrEmpty(Label) && string.IsNullOrEmpty(Icon);

        public void Normalize()
        {
            Label = Label ?? "";
            Icon = Icon ?? "";
            IconColor = IconColor ?? "";
            ChatText = ChatText ?? "";
            TargetWheel = TargetWheel ?? "";
            Order = string.IsNullOrEmpty(Order) ? "charge" : Order;
            ConsoleCommand = ConsoleCommand ?? "";
            Steps = Steps ?? new List<KeyStep>();
            if (Steps.Count > MaxSteps) Steps.RemoveRange(MaxSteps, Steps.Count - MaxSteps);
            foreach (KeyStep s in Steps) s.Normalize();
            Repeat = GeneralSettings.Clamp(Repeat, 1, 20);
        }
    }

    public sealed class KeyStep
    {
        public const int MaxKeys = 4;

        public string Keys { get; set; } = "";

        public int HoldMs { get; set; } = 60;

        public int WaitMs { get; set; } = 80;

        public List<InputKey> Parse()
        {
            var list = new List<InputKey>();
            if (string.IsNullOrEmpty(Keys)) return list;
            foreach (string part in Keys.Split('+'))
            {
                if (list.Count >= MaxKeys) break;
                if (Enum.TryParse(part.Trim(), true, out InputKey key) && key != InputKey.Invalid && !list.Contains(key)) list.Add(key);
            }
            return list;
        }

        public void Set(IEnumerable<InputKey> keys)
        {
            var parts = new List<string>();
            foreach (InputKey k in keys)
                if (parts.Count < MaxKeys) parts.Add(k.ToString());
            Keys = string.Join("+", parts);
        }

        public void Normalize()
        {
            Keys = Keys ?? "";
            HoldMs = GeneralSettings.Clamp(HoldMs, 16, 5000);
            WaitMs = GeneralSettings.Clamp(WaitMs, 0, 5000);
        }
    }
}
