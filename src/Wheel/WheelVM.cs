using System;
using CitadelRadialMenu.Assets;
using CitadelRadialMenu.Config;
using TaleWorlds.Library;

namespace CitadelRadialMenu.Wheel
{
    public sealed class WheelVM : CrmViewModel
    {
        private float _size, _opacity, _dimAlpha, _centerSize, _centerPos, _centerIconSize, _centerIconPos, _titleOffset, _hoverOffset, _helpOffset;
        private string _bgSprite = "", _ringSprite = "", _centerSprite = "", _centerRingSprite = "", _centerHlSprite = "", _centerIcon = "";
        private string _titleText = "", _hoverText = "", _helpText = "";
        private Color _highlightColor, _accentColor;
        private bool _isCenterHighlighted, _showTitle, _showHelp;

        public WheelVM()
        {
            Slots = new MBBindingList<WheelSlotVM>();
        }

        [DataSourceProperty] public MBBindingList<WheelSlotVM> Slots { get; }

        public void Build(WheelConfig wheel, AppearanceSettings look, bool hasHistory, float scaleOverride = 0f)
        {
            int n = wheel.SlotCount;
            float s = scaleOverride > 0f ? scaleOverride : look.Scale;
            Size = ModAssets.DesignSize * s;
            Opacity = look.Opacity;
            DimAlpha = look.DimBackground;
            BgSprite = ModAssets.BackgroundSprite;
            RingSprite = ModAssets.WheelSprite(n, "ring");
            CenterSprite = ModAssets.CenterSprite("center");
            CenterRingSprite = ModAssets.CenterSprite("center_ring");
            CenterHlSprite = ModAssets.CenterSprite("center_hl");
            CenterSize = ModAssets.CenterSize * s;
            CenterPos = (ModAssets.OuterRadius - ModAssets.CenterSize / 2f) * s;
            CenterIconSize = 56f * s;
            CenterIconPos = (ModAssets.OuterRadius - 28f) * s;
            CenterIcon = ModAssets.IconSprite(hasHistory ? "back" : "cross");
            HighlightColor = ModAssets.ParseColor(look.HighlightColor, Color.FromUint(0xFFA3231E));
            AccentColor = ModAssets.ParseColor(look.AccentColor, Color.FromUint(0xFFCDA860));
            ShowTitle = look.ShowTitle;
            ShowHelp = look.ShowHelp;
            TitleText = wheel.Name;
            TitleOffset = Size + 70f;
            HoverOffset = Size + 56f;
            HelpOffset = Size + 116f;
            Color defaultIcon = ModAssets.ParseColor(look.IconColor, Color.White);
            SliceBox[] boxes = ModAssets.Layout(n);
            Slots.Clear();
            double step = Math.PI * 2 / n;
            float iconRadius = (ModAssets.InnerRadius + ModAssets.OuterRadius) / 2f + 6f;
            float arc = (float)(step * iconRadius);
            float labelWidth = Math.Min(118f, arc * 0.98f);
            int bucket = s < 0.85f ? 0 : s < 1.2f ? 1 : 2;
            for (int i = 0; i < n; i++)
            {
                SlotConfig slot = i < wheel.Slots.Count ? wheel.Slots[i] : new SlotConfig();
                SliceBox box = boxes[i];
                double a = i * step;
                bool labels = look.ShowLabels && !string.IsNullOrEmpty(slot.Label);
                float cx = ModAssets.OuterRadius + iconRadius * (float)Math.Sin(a);
                float cy = ModAssets.OuterRadius - iconRadius * (float)Math.Cos(a) - (labels ? 10f : 0f);
                float icon = n > 10 ? 40f : 48f;
                var vm = new WheelSlotVM
                {
                    HlX = box.X * s,
                    HlY = box.Y * s,
                    HlW = box.Width * s,
                    HlH = box.Height * s,
                    HlSprite = ModAssets.WheelSprite(n, "hl" + i),
                    HighlightColor = HighlightColor,
                    IconSize = icon * s,
                    IconX = (cx - icon / 2f) * s,
                    IconY = (cy - icon / 2f) * s,
                    IconSprite = ModAssets.IconSprite(slot.Icon),
                    IconColor = ModAssets.ParseColor(slot.IconColor, defaultIcon),
                    LabelX = (cx - labelWidth / 2f) * s,
                    LabelY = (cy + icon / 2f) * s,
                    LabelW = labelWidth * s,
                    LabelH = 30f * s,
                    Label = labels ? slot.Label : "",
                    LabelBucket = bucket,
                    IsUsable = !slot.IsEmpty
                };
                Slots.Add(vm);
            }
        }

        public void SetHover(int index)
        {
            for (int i = 0; i < Slots.Count; i++) Slots[i].IsHighlighted = i == index;
            IsCenterHighlighted = index == -1;
        }

        [DataSourceProperty] public float Size { get => _size; set => Set(ref _size, value, nameof(Size)); }
        [DataSourceProperty] public float Opacity { get => _opacity; set => Set(ref _opacity, value, nameof(Opacity)); }
        [DataSourceProperty] public float DimAlpha { get => _dimAlpha; set => Set(ref _dimAlpha, value, nameof(DimAlpha)); }
        [DataSourceProperty] public float CenterSize { get => _centerSize; set => Set(ref _centerSize, value, nameof(CenterSize)); }
        [DataSourceProperty] public float CenterPos { get => _centerPos; set => Set(ref _centerPos, value, nameof(CenterPos)); }
        [DataSourceProperty] public float CenterIconSize { get => _centerIconSize; set => Set(ref _centerIconSize, value, nameof(CenterIconSize)); }
        [DataSourceProperty] public float CenterIconPos { get => _centerIconPos; set => Set(ref _centerIconPos, value, nameof(CenterIconPos)); }
        [DataSourceProperty] public float TitleOffset { get => _titleOffset; set => Set(ref _titleOffset, value, nameof(TitleOffset)); }
        [DataSourceProperty] public float HoverOffset { get => _hoverOffset; set => Set(ref _hoverOffset, value, nameof(HoverOffset)); }
        [DataSourceProperty] public float HelpOffset { get => _helpOffset; set => Set(ref _helpOffset, value, nameof(HelpOffset)); }
        [DataSourceProperty] public string BgSprite { get => _bgSprite; set => Set(ref _bgSprite, value, nameof(BgSprite)); }
        [DataSourceProperty] public string RingSprite { get => _ringSprite; set => Set(ref _ringSprite, value, nameof(RingSprite)); }
        [DataSourceProperty] public string CenterSprite { get => _centerSprite; set => Set(ref _centerSprite, value, nameof(CenterSprite)); }
        [DataSourceProperty] public string CenterRingSprite { get => _centerRingSprite; set => Set(ref _centerRingSprite, value, nameof(CenterRingSprite)); }
        [DataSourceProperty] public string CenterHlSprite { get => _centerHlSprite; set => Set(ref _centerHlSprite, value, nameof(CenterHlSprite)); }
        [DataSourceProperty] public string CenterIcon { get => _centerIcon; set => Set(ref _centerIcon, value, nameof(CenterIcon)); }
        [DataSourceProperty] public string TitleText { get => _titleText; set => Set(ref _titleText, value, nameof(TitleText)); }
        [DataSourceProperty] public string HoverText { get => _hoverText; set => Set(ref _hoverText, value, nameof(HoverText)); }
        [DataSourceProperty] public string HelpText { get => _helpText; set => Set(ref _helpText, value, nameof(HelpText)); }
        [DataSourceProperty] public Color HighlightColor { get => _highlightColor; set => Set(ref _highlightColor, value, nameof(HighlightColor)); }
        [DataSourceProperty] public Color AccentColor { get => _accentColor; set => Set(ref _accentColor, value, nameof(AccentColor)); }
        [DataSourceProperty] public bool IsCenterHighlighted { get => _isCenterHighlighted; set => Set(ref _isCenterHighlighted, value, nameof(IsCenterHighlighted)); }
        [DataSourceProperty] public bool ShowTitle { get => _showTitle; set => Set(ref _showTitle, value, nameof(ShowTitle)); }
        [DataSourceProperty] public bool ShowHelp { get => _showHelp; set => Set(ref _showHelp, value, nameof(ShowHelp)); }

    }

    public sealed class WheelSlotVM : CrmViewModel
    {
        private float _hlX, _hlY, _hlW, _hlH, _iconX, _iconY, _iconSize, _labelX, _labelY, _labelW, _labelH;
        private string _hlSprite = "", _iconSprite = "", _label = "";
        private Color _highlightColor, _iconColor;
        private bool _isHighlighted, _isUsable, _isSelected;
        private int _labelBucket;

        [DataSourceProperty] public float HlX { get => _hlX; set => Set(ref _hlX, value, nameof(HlX)); }
        [DataSourceProperty] public float HlY { get => _hlY; set => Set(ref _hlY, value, nameof(HlY)); }
        [DataSourceProperty] public float HlW { get => _hlW; set => Set(ref _hlW, value, nameof(HlW)); }
        [DataSourceProperty] public float HlH { get => _hlH; set => Set(ref _hlH, value, nameof(HlH)); }
        [DataSourceProperty] public float IconX { get => _iconX; set => Set(ref _iconX, value, nameof(IconX)); }
        [DataSourceProperty] public float IconY { get => _iconY; set => Set(ref _iconY, value, nameof(IconY)); }
        [DataSourceProperty] public float IconSize { get => _iconSize; set => Set(ref _iconSize, value, nameof(IconSize)); }
        [DataSourceProperty] public float LabelX { get => _labelX; set => Set(ref _labelX, value, nameof(LabelX)); }
        [DataSourceProperty] public float LabelY { get => _labelY; set => Set(ref _labelY, value, nameof(LabelY)); }
        [DataSourceProperty] public float LabelW { get => _labelW; set => Set(ref _labelW, value, nameof(LabelW)); }
        [DataSourceProperty] public float LabelH { get => _labelH; set => Set(ref _labelH, value, nameof(LabelH)); }
        [DataSourceProperty] public string HlSprite { get => _hlSprite; set => Set(ref _hlSprite, value, nameof(HlSprite)); }
        [DataSourceProperty] public string IconSprite
        {
            get => _iconSprite;
            set
            {
                Set(ref _iconSprite, value ?? "", nameof(IconSprite));
                OnPropertyChangedWithValue(HasIcon, nameof(HasIcon));
            }
        }
        [DataSourceProperty] public bool HasIcon => !string.IsNullOrEmpty(_iconSprite);
        [DataSourceProperty] public string Label { get => _label; set => Set(ref _label, value ?? "", nameof(Label)); }
        [DataSourceProperty] public Color HighlightColor { get => _highlightColor; set => Set(ref _highlightColor, value, nameof(HighlightColor)); }
        [DataSourceProperty] public Color IconColor { get => _iconColor; set => Set(ref _iconColor, value, nameof(IconColor)); }
        [DataSourceProperty] public bool IsHighlighted { get => _isHighlighted; set => Set(ref _isHighlighted, value, nameof(IsHighlighted)); }
        [DataSourceProperty] public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value, nameof(IsSelected)); }
        [DataSourceProperty] public bool IsUsable
        {
            get => _isUsable;
            set
            {
                Set(ref _isUsable, value, nameof(IsUsable));
                OnPropertyChangedWithValue(value ? 1f : 0.35f, nameof(IconAlpha));
            }
        }
        [DataSourceProperty] public float IconAlpha => _isUsable ? 1f : 0.35f;
        [DataSourceProperty] public int LabelBucket
        {
            get => _labelBucket;
            set
            {
                Set(ref _labelBucket, value, nameof(LabelBucket));
                OnPropertyChangedWithValue(value == 0, nameof(IsLabelSmall));
                OnPropertyChangedWithValue(value == 1, nameof(IsLabelMedium));
                OnPropertyChangedWithValue(value == 2, nameof(IsLabelLarge));
            }
        }
        [DataSourceProperty] public bool IsLabelSmall => _labelBucket == 0;
        [DataSourceProperty] public bool IsLabelMedium => _labelBucket == 1;
        [DataSourceProperty] public bool IsLabelLarge => _labelBucket == 2;

    }
}
