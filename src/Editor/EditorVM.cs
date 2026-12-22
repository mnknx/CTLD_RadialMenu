using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CitadelRadialMenu.Actions;
using CitadelRadialMenu.Assets;
using CitadelRadialMenu.Config;
using CitadelRadialMenu.Input;
using CitadelRadialMenu.Wheel;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CitadelRadialMenu.Editor
{
    public sealed class EditorVM : CrmViewModel
    {
        private enum Capture
        {
            None,
            WheelKey,
            EditorKey,
            Step
        }

        private const int IconsPerPage = 24;
        private const float PreviewScale = 0.62f;

        private static readonly int[] HoldSteps = { 16, 30, 60, 100, 150, 250, 400, 600, 1000, 1500, 2500, 5000 };
        private static readonly int[] WaitSteps = { 0, 30, 60, 80, 120, 200, 300, 500, 800, 1000, 1500, 2500, 5000 };
        private static readonly string[] Palette =
            { "#A3231EFF", "#D9461FFF", "#E0A030FF", "#CDA860FF", "#3FA35BFF", "#2C86C9FF", "#7A4FC2FF", "#C2C2C2FF", "#F2E6C8FF", "#FFFFFFFF" };

        private static SlotConfig _slotClipboard;

        private readonly Action<bool> _close;
        private RadialConfig _config;
        private int _wheelIndex;
        private int _slotIndex;
        private int _iconPage;
        private int _iconSet;
        private Capture _capture;
        private int _captureStep = -1;
        private float _captureAge;
        private readonly List<InputKey> _captureMods = new List<InputKey>();
        private bool _resetArmed;
        private bool _escapeConsumed;

        private string _wheelName = "", _wheelKeyText = "", _modifierText = "", _modeText = "", _slotCountText = "", _availabilityText = "",
            _enabledText = "", _slotTitle = "", _slotLabel = "", _actionText = "", _repeatText = "", _chatText = "", _chatChannelText = "",
            _targetText = "", _iconPageText = "", _iconSetText = "", _orderText = "", _orderTargetText = "", _consoleText = "", _showResultText = "", _functionText = "", _functionHint = "", _statusText = "", _captureText = "", _scaleText = "", _opacityText = "", _dimText = "",
            _labelsText = "", _titleText = "", _helpText = "", _editorKeyText = "", _delayText = "", _aliveText = "", _soundText = "",
            _resetText = "", _slotIconSprite = "", _startMessageText = "";
        private bool _isOrderAction, _isConsoleAction, _isFunctionAction;
        private bool _isAppearancePage, _isKeysAction, _isChatAction, _isWheelAction, _isCapturing, _hasWheel, _canAddStep;
        private Color _slotIconColor = Color.White;

        public EditorVM(Action<bool> close)
        {
            _close = close;
            _config = ConfigStore.Clone(ConfigStore.Current);
            Wheels = new MBBindingList<ChoiceVM>();
            SlotButtons = new MBBindingList<ChoiceVM>();
            IconChoices = new MBBindingList<ChoiceVM>();
            IconColors = new MBBindingList<ChoiceVM>();
            HighlightColors = new MBBindingList<ChoiceVM>();
            AccentColors = new MBBindingList<ChoiceVM>();
            DefaultIconColors = new MBBindingList<ChoiceVM>();
            Steps = new MBBindingList<StepVM>();
            Preview = new WheelVM();
            ResetText = T("crm_reset", "Reset to defaults");
            RefreshAll();
        }

        public bool IsCapturingKey
        {
            get
            {
                if (_escapeConsumed)
                {
                    _escapeConsumed = false;
                    return true;
                }
                return _capture != Capture.None;
            }
        }

        [DataSourceProperty] public MBBindingList<ChoiceVM> Wheels { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> SlotButtons { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> IconChoices { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> IconColors { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> HighlightColors { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> AccentColors { get; }
        [DataSourceProperty] public MBBindingList<ChoiceVM> DefaultIconColors { get; }
        [DataSourceProperty] public MBBindingList<StepVM> Steps { get; }
        [DataSourceProperty] public WheelVM Preview { get; }

        [DataSourceProperty] public string TxtTitle => "CITADEL RADIAL MENU";
        [DataSourceProperty] public string TxtWheelsTab => T("crm_tab_wheels", "Wheels");
        [DataSourceProperty] public string TxtLookTab => T("crm_tab_look", "Appearance & settings");
        [DataSourceProperty] public string TxtWheels => T("crm_wheels", "WHEELS");
        [DataSourceProperty] public string TxtNew => T("crm_new", "New");
        [DataSourceProperty] public string TxtCopy => T("crm_copy", "Copy");
        [DataSourceProperty] public string TxtDelete => T("crm_delete", "Delete");
        [DataSourceProperty] public string TxtName => T("crm_name", "Name");
        [DataSourceProperty] public string TxtKey => T("crm_key", "Open key");
        [DataSourceProperty] public string TxtModifier => T("crm_modifier", "Modifier");
        [DataSourceProperty] public string TxtMode => T("crm_mode", "Mode");
        [DataSourceProperty] public string TxtSlots => T("crm_slots", "Slices");
        [DataSourceProperty] public string TxtAvailable => T("crm_available", "Usable");
        [DataSourceProperty] public string TxtEnabled => T("crm_enabled", "Enabled");
        [DataSourceProperty] public string TxtClear => T("crm_clear", "Clear");
        [DataSourceProperty] public string TxtLabel => T("crm_label", "Label");
        [DataSourceProperty] public string TxtIcon => T("crm_icon", "Icon");
        [DataSourceProperty] public string TxtIconColor => T("crm_icon_color", "Icon colour");
        [DataSourceProperty] public string TxtAction => T("crm_action", "Action");
        [DataSourceProperty] public string TxtAddStep => T("crm_add_step", "Add step");
        [DataSourceProperty] public string TxtRepeat => T("crm_repeat", "Repeat");
        [DataSourceProperty] public string TxtHold => T("crm_hold", "Hold");
        [DataSourceProperty] public string TxtWait => T("crm_wait", "Then wait");
        [DataSourceProperty] public string TxtMessage => T("crm_message", "Message");
        [DataSourceProperty] public string TxtChannel => T("crm_channel", "Send to");
        [DataSourceProperty] public string TxtTarget => T("crm_target", "Wheel to open");
        [DataSourceProperty] public string TxtPaste => T("crm_paste", "Paste");
        [DataSourceProperty] public string TxtOrder => T("crm_order", "Order");
        [DataSourceProperty] public string TxtOrderTarget => T("crm_order_target", "Troops");
        [DataSourceProperty] public string TxtCommand => T("crm_command", "Command");
        [DataSourceProperty] public string TxtShowResult => T("crm_show_result", "Show result");
        [DataSourceProperty] public string TxtConsoleHint => T("crm_console_hint", "A developer console command, e.g. campaign.add_gold_to_hero 1000. Cheat commands need cheat mode.");
        [DataSourceProperty] public string TxtFunction => T("crm_function", "Function");
        [DataSourceProperty] public string TxtMoveLeft => "<";
        [DataSourceProperty] public string TxtMoveRight => ">";
        [DataSourceProperty] public string TxtSave => T("crm_save", "Save");
        [DataSourceProperty] public string TxtCancel => T("crm_cancel", "Cancel");
        [DataSourceProperty] public string TxtExport => T("crm_export", "Copy all to clipboard");
        [DataSourceProperty] public string TxtImport => T("crm_import", "Paste from clipboard");
        [DataSourceProperty] public string TxtScale => T("crm_scale", "Wheel size");
        [DataSourceProperty] public string TxtOpacity => T("crm_opacity", "Opacity");
        [DataSourceProperty] public string TxtDim => T("crm_dim", "Darken screen");
        [DataSourceProperty] public string TxtHighlight => T("crm_highlight", "Highlight colour");
        [DataSourceProperty] public string TxtAccent => T("crm_accent", "Edge colour");
        [DataSourceProperty] public string TxtDefaultIcon => T("crm_default_icon", "Icon colour");
        [DataSourceProperty] public string TxtLabels => T("crm_labels", "Slice labels");
        [DataSourceProperty] public string TxtShowTitle => T("crm_show_title", "Wheel title");
        [DataSourceProperty] public string TxtShowHelp => T("crm_show_help", "Help line");
        [DataSourceProperty] public string TxtEditorKey => T("crm_editor_key", "Editor key");
        [DataSourceProperty] public string TxtDelay => T("crm_delay", "Action delay");
        [DataSourceProperty] public string TxtAlive => T("crm_alive", "Only while alive");
        [DataSourceProperty] public string TxtSounds => T("crm_sounds", "Sounds");
        [DataSourceProperty] public string TxtStartMessage => T("crm_start_message", "Start message in chat");
        [DataSourceProperty] public string TxtPreview => T("crm_preview", "Preview");
        [DataSourceProperty] public string TxtSlot => T("crm_slot_list", "Slices");
        [DataSourceProperty] public string TxtNoWheel => T("crm_no_wheel", "No wheel yet. Click New.");

        [DataSourceProperty] public string WheelName
        {
            get => _wheelName;
            set
            {
                Set(ref _wheelName, value ?? "", nameof(WheelName));
                WheelConfig w = CurrentWheel;
                if (w == null || w.Name == _wheelName) return;
                w.Name = _wheelName;
                RefreshWheelList();
                RefreshTargetText();
            }
        }
        [DataSourceProperty] public string WheelKeyText { get => _wheelKeyText; set => Set(ref _wheelKeyText, value, nameof(WheelKeyText)); }
        [DataSourceProperty] public string ModifierText { get => _modifierText; set => Set(ref _modifierText, value, nameof(ModifierText)); }
        [DataSourceProperty] public string ModeText { get => _modeText; set => Set(ref _modeText, value, nameof(ModeText)); }
        [DataSourceProperty] public string SlotCountText { get => _slotCountText; set => Set(ref _slotCountText, value, nameof(SlotCountText)); }
        [DataSourceProperty] public string AvailabilityText { get => _availabilityText; set => Set(ref _availabilityText, value, nameof(AvailabilityText)); }
        [DataSourceProperty] public string EnabledText { get => _enabledText; set => Set(ref _enabledText, value, nameof(EnabledText)); }
        [DataSourceProperty] public string SlotTitle { get => _slotTitle; set => Set(ref _slotTitle, value, nameof(SlotTitle)); }
        [DataSourceProperty] public string SlotLabel
        {
            get => _slotLabel;
            set
            {
                Set(ref _slotLabel, value ?? "", nameof(SlotLabel));
                SlotConfig s = CurrentSlot;
                if (s == null || s.Label == _slotLabel) return;
                s.Label = _slotLabel;
                RefreshSlotButtons();
                RefreshPreview();
            }
        }
        [DataSourceProperty] public string SlotIconSprite
        {
            get => _slotIconSprite;
            set
            {
                Set(ref _slotIconSprite, value ?? "", nameof(SlotIconSprite));
                OnPropertyChangedWithValue(HasSlotIcon, nameof(HasSlotIcon));
            }
        }
        [DataSourceProperty] public bool HasSlotIcon => !string.IsNullOrEmpty(_slotIconSprite);
        [DataSourceProperty] public Color SlotIconColor { get => _slotIconColor; set => Set(ref _slotIconColor, value, nameof(SlotIconColor)); }
        [DataSourceProperty] public string ActionText { get => _actionText; set => Set(ref _actionText, value, nameof(ActionText)); }
        [DataSourceProperty] public string RepeatText { get => _repeatText; set => Set(ref _repeatText, value, nameof(RepeatText)); }
        [DataSourceProperty] public string ChatText
        {
            get => _chatText;
            set
            {
                Set(ref _chatText, value ?? "", nameof(ChatText));
                SlotConfig s = CurrentSlot;
                if (s == null || s.ChatText == _chatText) return;
                s.ChatText = _chatText;
            }
        }
        [DataSourceProperty] public string ChatChannelText { get => _chatChannelText; set => Set(ref _chatChannelText, value, nameof(ChatChannelText)); }
        [DataSourceProperty] public string TargetText { get => _targetText; set => Set(ref _targetText, value, nameof(TargetText)); }
        [DataSourceProperty] public string IconPageText { get => _iconPageText; set => Set(ref _iconPageText, value, nameof(IconPageText)); }
        [DataSourceProperty] public string IconSetText { get => _iconSetText; set => Set(ref _iconSetText, value, nameof(IconSetText)); }
        [DataSourceProperty] public string StatusText { get => _statusText; set => Set(ref _statusText, value, nameof(StatusText)); }
        [DataSourceProperty] public string CaptureText { get => _captureText; set => Set(ref _captureText, value, nameof(CaptureText)); }
        [DataSourceProperty] public string ScaleText { get => _scaleText; set => Set(ref _scaleText, value, nameof(ScaleText)); }
        [DataSourceProperty] public string OpacityText { get => _opacityText; set => Set(ref _opacityText, value, nameof(OpacityText)); }
        [DataSourceProperty] public string DimText { get => _dimText; set => Set(ref _dimText, value, nameof(DimText)); }
        [DataSourceProperty] public string LabelsText { get => _labelsText; set => Set(ref _labelsText, value, nameof(LabelsText)); }
        [DataSourceProperty] public string ShowTitleText { get => _titleText; set => Set(ref _titleText, value, nameof(ShowTitleText)); }
        [DataSourceProperty] public string ShowHelpText { get => _helpText; set => Set(ref _helpText, value, nameof(ShowHelpText)); }
        [DataSourceProperty] public string EditorKeyText { get => _editorKeyText; set => Set(ref _editorKeyText, value, nameof(EditorKeyText)); }
        [DataSourceProperty] public string DelayText { get => _delayText; set => Set(ref _delayText, value, nameof(DelayText)); }
        [DataSourceProperty] public string AliveText { get => _aliveText; set => Set(ref _aliveText, value, nameof(AliveText)); }
        [DataSourceProperty] public string SoundText { get => _soundText; set => Set(ref _soundText, value, nameof(SoundText)); }
        [DataSourceProperty] public string StartMessageText { get => _startMessageText; set => Set(ref _startMessageText, value, nameof(StartMessageText)); }
        [DataSourceProperty] public string ResetText { get => _resetText; set => Set(ref _resetText, value, nameof(ResetText)); }
        [DataSourceProperty] public bool IsAppearancePage
        {
            get => _isAppearancePage;
            set
            {
                Set(ref _isAppearancePage, value, nameof(IsAppearancePage));
                OnPropertyChangedWithValue(!value, nameof(IsWheelPage));
            }
        }
        [DataSourceProperty] public bool IsWheelPage => !_isAppearancePage;
        [DataSourceProperty] public bool IsKeysAction { get => _isKeysAction; set => Set(ref _isKeysAction, value, nameof(IsKeysAction)); }
        [DataSourceProperty] public bool IsChatAction { get => _isChatAction; set => Set(ref _isChatAction, value, nameof(IsChatAction)); }
        [DataSourceProperty] public bool IsWheelAction { get => _isWheelAction; set => Set(ref _isWheelAction, value, nameof(IsWheelAction)); }
        [DataSourceProperty] public bool IsOrderAction { get => _isOrderAction; set => Set(ref _isOrderAction, value, nameof(IsOrderAction)); }
        [DataSourceProperty] public bool IsConsoleAction { get => _isConsoleAction; set => Set(ref _isConsoleAction, value, nameof(IsConsoleAction)); }
        [DataSourceProperty] public bool IsFunctionAction { get => _isFunctionAction; set => Set(ref _isFunctionAction, value, nameof(IsFunctionAction)); }
        [DataSourceProperty] public string OrderText { get => _orderText; set => Set(ref _orderText, value, nameof(OrderText)); }
        [DataSourceProperty] public string OrderTargetText { get => _orderTargetText; set => Set(ref _orderTargetText, value, nameof(OrderTargetText)); }
        [DataSourceProperty] public string ShowResultText { get => _showResultText; set => Set(ref _showResultText, value, nameof(ShowResultText)); }
        [DataSourceProperty] public string FunctionText { get => _functionText; set => Set(ref _functionText, value, nameof(FunctionText)); }
        [DataSourceProperty] public string FunctionHint { get => _functionHint; set => Set(ref _functionHint, value, nameof(FunctionHint)); }
        [DataSourceProperty] public string ConsoleText
        {
            get => _consoleText;
            set
            {
                Set(ref _consoleText, value ?? "", nameof(ConsoleText));
                SlotConfig s = CurrentSlot;
                if (s == null || s.ConsoleCommand == _consoleText) return;
                s.ConsoleCommand = _consoleText;
            }
        }
        [DataSourceProperty] public bool IsCapturing { get => _isCapturing; set => Set(ref _isCapturing, value, nameof(IsCapturing)); }
        [DataSourceProperty] public bool HasWheel
        {
            get => _hasWheel;
            set
            {
                Set(ref _hasWheel, value, nameof(HasWheel));
                OnPropertyChangedWithValue(!value, nameof(HasNoWheel));
            }
        }
        [DataSourceProperty] public bool HasNoWheel => !_hasWheel;
        [DataSourceProperty] public bool CanAddStep { get => _canAddStep; set => Set(ref _canAddStep, value, nameof(CanAddStep)); }

        private WheelConfig CurrentWheel => _wheelIndex >= 0 && _wheelIndex < _config.Wheels.Count ? _config.Wheels[_wheelIndex] : null;

        private SlotConfig CurrentSlot
        {
            get
            {
                WheelConfig w = CurrentWheel;
                if (w == null) return null;
                if (_slotIndex >= w.SlotCount) _slotIndex = w.SlotCount - 1;
                if (_slotIndex < 0) _slotIndex = 0;
                return w.Slots[_slotIndex];
            }
        }

        private static string T(string id, string text) => new TextObject("{=" + id + "}" + text).ToString();

        private static string OnOff(bool v) => v ? T("crm_on", "On") : T("crm_off", "Off");

        private void Status(string text) => StatusText = text ?? "";

        private void RefreshAll()
        {
            RefreshWheelList();
            RefreshWheel();
            RefreshAppearance();
        }

        private void RefreshWheelList()
        {
            Wheels.Clear();
            for (int i = 0; i < _config.Wheels.Count; i++)
            {
                WheelConfig w = _config.Wheels[i];
                string key = w.HasKey ? "  [" + KeyNames.Combo(w.Modifier, w.Key) + "]" : "";
                string name = string.IsNullOrEmpty(w.Name) ? "?" : w.Name;
                Wheels.Add(new ChoiceVM(i, c => SelectWheel(c.Index)) { Text = name + key + (w.Enabled ? "" : "  (" + T("crm_off", "Off") + ")"), IsSelected = i == _wheelIndex });
            }
        }

        private void RefreshWheel()
        {
            WheelConfig w = CurrentWheel;
            HasWheel = w != null;
            if (w == null)
            {
                SlotButtons.Clear();
                Steps.Clear();
                return;
            }
            _wheelName = w.Name;
            OnPropertyChangedWithValue(_wheelName, nameof(WheelName));
            WheelKeyText = KeyNames.Combo(w.Modifier, w.Key);
            ModifierText = ModifierName(w.Modifier);
            ModeText = w.Mode == OpenMode.Hold ? T("crm_mode_hold", "Hold, release to choose") : T("crm_mode_toggle", "Press to open / close");
            SlotCountText = w.SlotCount.ToString(CultureInfo.InvariantCulture);
            AvailabilityText = AvailabilityName(w.Availability);
            EnabledText = OnOff(w.Enabled);
            RefreshSlotButtons();
            RefreshSlot();
        }

        private void RefreshSlotButtons()
        {
            WheelConfig w = CurrentWheel;
            SlotButtons.Clear();
            if (w == null) return;
            for (int i = 0; i < w.SlotCount; i++)
            {
                SlotConfig s = w.Slots[i];
                string text = (i + 1).ToString(CultureInfo.InvariantCulture);
                SlotButtons.Add(new ChoiceVM(i, c => SelectSlot(c.Index))
                {
                    Text = text,
                    Sprite = ModAssets.IconSprite(s.Icon),
                    Color = ModAssets.ParseColor(string.IsNullOrEmpty(s.IconColor) ? _config.Appearance.IconColor : s.IconColor, Color.White),
                    IsSelected = i == _slotIndex
                });
            }
        }

        private void RefreshSlot()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            SlotTitle = T("crm_slice", "SLICE") + " " + (_slotIndex + 1).ToString(CultureInfo.InvariantCulture);
            _slotLabel = s.Label;
            OnPropertyChangedWithValue(_slotLabel, nameof(SlotLabel));
            SlotIconSprite = ModAssets.IconSprite(s.Icon);
            SlotIconColor = ModAssets.ParseColor(string.IsNullOrEmpty(s.IconColor) ? _config.Appearance.IconColor : s.IconColor, Color.White);
            ActionText = ActionName(s.Action);
            IsKeysAction = s.Action == SlotAction.Keys;
            IsChatAction = s.Action == SlotAction.Chat;
            IsWheelAction = s.Action == SlotAction.OpenWheel;
            IsOrderAction = s.Action == SlotAction.Order;
            IsConsoleAction = s.Action == SlotAction.Console;
            IsFunctionAction = s.Action == SlotAction.Function;
            OrderText = GameActions.FindOrder(s.Order).Display;
            OrderTargetText = GameActions.TargetName(s.OrderTarget);
            _consoleText = s.ConsoleCommand;
            OnPropertyChangedWithValue(_consoleText, nameof(ConsoleText));
            ShowResultText = OnOff(s.ShowResult);
            FunctionInfo fn = GameActions.FindFunction(s.Function);
            FunctionText = fn.Display;
            FunctionHint = fn.HintText;
            _chatText = s.ChatText;
            OnPropertyChangedWithValue(_chatText, nameof(ChatText));
            ChatChannelText = s.ChatChannel == ChatChannel.Team ? T("crm_team", "Team") : T("crm_all", "Everyone");
            RepeatText = s.Repeat.ToString(CultureInfo.InvariantCulture) + "x";
            RefreshTargetText();
            RefreshSteps();
            RefreshIconGrid();
            RefreshSwatches(IconColors, s.IconColor, true, c => SetSlotColor(c.Key));
            RefreshPreview();
        }

        private void RefreshTargetText()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            WheelConfig target = _config.FindWheel(s.TargetWheel);
            TargetText = target != null ? target.Name : T("crm_none", "(none)");
        }

        private void RefreshSteps()
        {
            SlotConfig s = CurrentSlot;
            Steps.Clear();
            if (s == null) return;
            for (int i = 0; i < s.Steps.Count; i++)
            {
                KeyStep step = s.Steps[i];
                Steps.Add(new StepVM(this, i)
                {
                    IndexText = (i + 1).ToString(CultureInfo.InvariantCulture),
                    KeysText = _capture == Capture.Step && _captureStep == i ? T("crm_press", "Press...") : KeyNames.Chord(step.Parse()),
                    HoldText = step.HoldMs + " ms",
                    WaitText = step.WaitMs + " ms",
                    IsCapturing = _capture == Capture.Step && _captureStep == i
                });
            }
            CanAddStep = s.Steps.Count < SlotConfig.MaxSteps;
        }

        private void RefreshIconGrid()
        {
            IReadOnlyList<IconSet> sets = ModAssets.IconSets;
            if (_iconSet < 0 || _iconSet >= sets.Count) _iconSet = 0;
            IconSetText = T("crm_iconset_" + sets[_iconSet].Id, sets[_iconSet].Name) + "  (" + (_iconSet + 1) + "/" + sets.Count + ")";
            IReadOnlyList<string> icons = sets[_iconSet].Sprites;
            int pages = Math.Max(1, (icons.Count + IconsPerPage - 1) / IconsPerPage);
            if (_iconPage >= pages) _iconPage = pages - 1;
            if (_iconPage < 0) _iconPage = 0;
            IconPageText = (_iconPage + 1) + " / " + pages;
            SlotConfig s = CurrentSlot;
            IconChoices.Clear();
            for (int i = _iconPage * IconsPerPage; i < Math.Min(icons.Count, (_iconPage + 1) * IconsPerPage); i++)
            {
                string icon = icons[i];
                IconChoices.Add(new ChoiceVM(i, c => SetIcon(c.Key)) { Key = icon, Sprite = ModAssets.IconSprite(icon), IsSelected = s != null && ModAssets.Normalize(s.Icon) == icon });
            }
        }

        private void RefreshSwatches(MBBindingList<ChoiceVM> list, string current, bool allowDefault, Action<ChoiceVM> onSelect)
        {
            list.Clear();
            int index = 0;
            if (allowDefault)
                list.Add(new ChoiceVM(index++, onSelect) { Key = "", Text = "A", Color = new Color(0.25f, 0.22f, 0.2f), IsSelected = string.IsNullOrEmpty(current) });
            foreach (string hex in Palette)
                list.Add(new ChoiceVM(index++, onSelect)
                {
                    Key = hex,
                    Color = ModAssets.ParseColor(hex, Color.White),
                    IsSelected = string.Equals(current, hex, StringComparison.OrdinalIgnoreCase)
                });
        }

        private void RefreshPreview()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            Preview.Build(w, _config.Appearance, false, PreviewScale);
            Preview.SetHover(-2);
            for (int i = 0; i < Preview.Slots.Count; i++) Preview.Slots[i].IsSelected = i == _slotIndex;
            Preview.TitleText = "";
            Preview.DimAlpha = 0f;
        }

        private void RefreshAppearance()
        {
            AppearanceSettings a = _config.Appearance;
            GeneralSettings g = _config.General;
            ScaleText = Percent(a.Scale);
            OpacityText = Percent(a.Opacity);
            DimText = Percent(a.DimBackground);
            LabelsText = OnOff(a.ShowLabels);
            ShowTitleText = OnOff(a.ShowTitle);
            ShowHelpText = OnOff(a.ShowHelp);
            EditorKeyText = _capture == Capture.EditorKey ? T("crm_press", "Press...") : KeyNames.Combo(g.EditorModifier, g.EditorKey);
            DelayText = (int)Math.Round(g.ActionDelay * 1000f) + " ms";
            AliveText = OnOff(g.CloseOnDeath);
            SoundText = OnOff(g.PlaySounds);
            StartMessageText = OnOff(g.ShowStartMessage);
            RefreshSwatches(HighlightColors, a.HighlightColor, false, c => { _config.Appearance.HighlightColor = c.Key; RefreshAppearance(); RefreshPreview(); });
            RefreshSwatches(AccentColors, a.AccentColor, false, c => { _config.Appearance.AccentColor = c.Key; RefreshAppearance(); RefreshPreview(); });
            RefreshSwatches(DefaultIconColors, a.IconColor, false, c => { _config.Appearance.IconColor = c.Key; RefreshAppearance(); RefreshSlotButtons(); RefreshSlot(); });
        }

        private static string Percent(float v) => (int)Math.Round(v * 100f) + "%";

        private static string ModifierName(KeyModifier m) => m == KeyModifier.None ? T("crm_none", "(none)") : m.ToString();

        private static string AvailabilityName(Availability a)
        {
            switch (a)
            {
                case Availability.OnFoot: return T("crm_on_foot", "On foot only");
                case Availability.Mounted: return T("crm_mounted", "Mounted only");
                default: return T("crm_always", "Always");
            }
        }

        private static string ActionName(SlotAction a)
        {
            switch (a)
            {
                case SlotAction.Keys: return T("crm_action_keys", "Press keys");
                case SlotAction.Chat: return T("crm_action_chat", "Chat message");
                case SlotAction.OpenWheel: return T("crm_action_wheel", "Open another wheel");
                case SlotAction.Order: return T("crm_action_order", "Order troops");
                case SlotAction.Console: return T("crm_action_console", "Console command");
                case SlotAction.Function: return T("crm_action_function", "Game function");
                default: return T("crm_action_none", "Nothing");
            }
        }

        private void SelectWheel(int index)
        {
            EndCapture();
            _wheelIndex = index;
            _slotIndex = 0;
            _iconPage = 0;
            ShowIconOf(CurrentSlot);
            IsAppearancePage = false;
            RefreshWheelList();
            RefreshWheel();
        }

        private void SelectSlot(int index)
        {
            EndCapture();
            _slotIndex = index;
            ShowIconOf(CurrentSlot);
            RefreshSlotButtons();
            RefreshSlot();
        }

        private void ShowIconOf(SlotConfig s)
        {
            if (s == null || string.IsNullOrEmpty(s.Icon)) return;
            string name = ModAssets.Normalize(s.Icon);
            _iconSet = ModAssets.SetIndexOf(name);
            int index = 0;
            IReadOnlyList<string> list = ModAssets.IconSets[_iconSet].Sprites;
            for (int i = 0; i < list.Count; i++)
                if (list[i] == name) index = i;
            _iconPage = index / IconsPerPage;
        }

        private void SetIcon(string icon)
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.Icon = ModAssets.Normalize(s.Icon) == icon ? "" : icon;
            RefreshSlotButtons();
            RefreshSlot();
        }

        private void SetSlotColor(string hex)
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.IconColor = hex;
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteShowWheels()
        {
            EndCapture();
            IsAppearancePage = false;
        }

        public void ExecuteShowLook()
        {
            EndCapture();
            IsAppearancePage = true;
            RefreshAppearance();
        }

        public void ExecuteNewWheel()
        {
            if (_config.Wheels.Count >= RadialConfig.MaxWheels)
            {
                Status(T("crm_max_wheels", "You can have at most 12 wheels."));
                return;
            }
            var w = new WheelConfig { Name = T("crm_wheel", "Wheel") + " " + (_config.Wheels.Count + 1) };
            w.Normalize();
            _config.Wheels.Add(w);
            SelectWheel(_config.Wheels.Count - 1);
            Status(T("crm_wheel_added", "New wheel added. Give it a key to open it."));
        }

        public void ExecuteCopyWheel()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            if (_config.Wheels.Count >= RadialConfig.MaxWheels)
            {
                Status(T("crm_max_wheels", "You can have at most 12 wheels."));
                return;
            }
            var probe = new RadialConfig();
            probe.Wheels.Add(w);
            WheelConfig copy = ConfigStore.Clone(probe).Wheels[0];
            copy.Id = WheelConfig.NewId();
            copy.Name = w.Name + " 2";
            copy.Key = InputKey.Invalid;
            _config.Wheels.Add(copy);
            SelectWheel(_config.Wheels.Count - 1);
        }

        public void ExecuteDeleteWheel()
        {
            if (CurrentWheel == null) return;
            _config.Wheels.RemoveAt(_wheelIndex);
            _wheelIndex = Math.Min(_wheelIndex, _config.Wheels.Count - 1);
            if (_wheelIndex < 0) _wheelIndex = 0;
            _slotIndex = 0;
            RefreshWheelList();
            RefreshWheel();
        }

        public void ExecuteCaptureWheelKey() => StartCapture(Capture.WheelKey, -1);

        public void ExecuteClearWheelKey()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            EndCapture();
            w.Key = InputKey.Invalid;
            w.Modifier = KeyModifier.None;
            RefreshWheelList();
            RefreshWheel();
        }

        public void ExecuteCycleModifier()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            w.Modifier = (KeyModifier)(((int)w.Modifier + 1) % 4);
            RefreshWheelList();
            RefreshWheel();
        }

        public void ExecuteCycleMode()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            w.Mode = w.Mode == OpenMode.Toggle ? OpenMode.Hold : OpenMode.Toggle;
            RefreshWheel();
        }

        public void ExecuteSlotsMinus() => ChangeSlotCount(-1);

        public void ExecuteSlotsPlus() => ChangeSlotCount(1);

        private void ChangeSlotCount(int delta)
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            w.SlotCount = Math.Max(WheelConfig.MinSlots, Math.Min(WheelConfig.MaxSlots, w.SlotCount + delta));
            if (_slotIndex >= w.SlotCount) _slotIndex = w.SlotCount - 1;
            RefreshWheel();
        }

        public void ExecuteCycleAvailability()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            w.Availability = (Availability)(((int)w.Availability + 1) % 3);
            RefreshWheel();
        }

        public void ExecuteToggleEnabled()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            w.Enabled = !w.Enabled;
            RefreshWheelList();
            RefreshWheel();
        }

        public void ExecuteMoveSlotLeft() => MoveSlot(-1);

        public void ExecuteMoveSlotRight() => MoveSlot(1);

        private void MoveSlot(int delta)
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            int other = (_slotIndex + delta + w.SlotCount) % w.SlotCount;
            SlotConfig a = w.Slots[_slotIndex];
            w.Slots[_slotIndex] = w.Slots[other];
            w.Slots[other] = a;
            _slotIndex = other;
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteCopySlot()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            _slotClipboard = CloneSlot(s);
            Status(T("crm_slot_copied", "Slice copied."));
        }

        public void ExecutePasteSlot()
        {
            WheelConfig w = CurrentWheel;
            if (w == null || _slotClipboard == null) return;
            w.Slots[_slotIndex] = CloneSlot(_slotClipboard);
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteClearSlot()
        {
            WheelConfig w = CurrentWheel;
            if (w == null) return;
            EndCapture();
            w.Slots[_slotIndex] = new SlotConfig();
            RefreshSlotButtons();
            RefreshSlot();
        }

        private static SlotConfig CloneSlot(SlotConfig s)
        {
            var copy = new SlotConfig
            {
                Label = s.Label,
                Icon = s.Icon,
                IconColor = s.IconColor,
                Action = s.Action,
                Repeat = s.Repeat,
                ChatText = s.ChatText,
                ChatChannel = s.ChatChannel,
                TargetWheel = s.TargetWheel
            };
            foreach (KeyStep st in s.Steps) copy.Steps.Add(new KeyStep { Keys = st.Keys, HoldMs = st.HoldMs, WaitMs = st.WaitMs });
            return copy;
        }

        private int IconCount => ModAssets.IconSets[Math.Max(0, Math.Min(_iconSet, ModAssets.IconSets.Count - 1))].Sprites.Count;

        public void ExecuteIconPrevPage()
        {
            _iconPage--;
            if (_iconPage < 0) _iconPage = Math.Max(0, (IconCount - 1) / IconsPerPage);
            RefreshIconGrid();
        }

        public void ExecuteIconNextPage()
        {
            _iconPage++;
            if (_iconPage * IconsPerPage >= IconCount) _iconPage = 0;
            RefreshIconGrid();
        }

        public void ExecuteIconSetNext()
        {
            _iconSet = (_iconSet + 1) % ModAssets.IconSets.Count;
            _iconPage = 0;
            RefreshIconGrid();
        }

        public void ExecuteIconSetPrev()
        {
            _iconSet = (_iconSet - 1 + ModAssets.IconSets.Count) % ModAssets.IconSets.Count;
            _iconPage = 0;
            RefreshIconGrid();
        }

        public void ExecuteClearIcon()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.Icon = "";
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteCycleActionBack()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            EndCapture();
            s.Action = (SlotAction)(((int)s.Action + 6) % 7);
            if (s.Action == SlotAction.Keys && s.Steps.Count == 0) s.Steps.Add(new KeyStep());
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteCycleAction()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            EndCapture();
            s.Action = (SlotAction)(((int)s.Action + 1) % 7);
            if (s.Action == SlotAction.Keys && s.Steps.Count == 0) s.Steps.Add(new KeyStep());
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteAddStep()
        {
            SlotConfig s = CurrentSlot;
            if (s == null || s.Steps.Count >= SlotConfig.MaxSteps) return;
            s.Steps.Add(new KeyStep());
            RefreshSteps();
            CaptureStep(s.Steps.Count - 1);
        }

        public void ExecuteRepeatMinus() => ChangeRepeat(-1);

        public void ExecuteRepeatPlus() => ChangeRepeat(1);

        private void ChangeRepeat(int delta)
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.Repeat = Math.Max(1, Math.Min(20, s.Repeat + delta));
            RepeatText = s.Repeat.ToString(CultureInfo.InvariantCulture) + "x";
        }

        public void ExecuteCycleOrder() => ChangeOrder(1);

        public void ExecuteCycleOrderBack() => ChangeOrder(-1);

        private void ChangeOrder(int delta)
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            var orders = GameActions.Orders;
            int i = 0;
            for (int k = 0; k < orders.Count; k++)
                if (orders[k].Key == s.Order) i = k;
            s.Order = orders[(i + delta + orders.Count) % orders.Count].Key;
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteCycleOrderTarget()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.OrderTarget = s.OrderTarget == OrderTarget.HeavyCavalry ? OrderTarget.All : (OrderTarget)((int)s.OrderTarget + 1);
            RefreshSlot();
        }

        public void ExecuteToggleShowResult()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.ShowResult = !s.ShowResult;
            RefreshSlot();
        }

        public void ExecuteCycleFunction()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            var list = GameActions.Functions;
            int i = 0;
            for (int k = 0; k < list.Count; k++)
                if (list[k].Function == s.Function) i = k;
            s.Function = list[(i + 1) % list.Count].Function;
            RefreshSlotButtons();
            RefreshSlot();
        }

        public void ExecuteCycleChannel()
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            s.ChatChannel = s.ChatChannel == ChatChannel.All ? ChatChannel.Team : ChatChannel.All;
            RefreshSlot();
        }

        public void ExecuteCycleTarget()
        {
            SlotConfig s = CurrentSlot;
            WheelConfig w = CurrentWheel;
            if (s == null || w == null) return;
            List<WheelConfig> others = _config.Wheels.Where(x => x != w).ToList();
            if (others.Count == 0)
            {
                Status(T("crm_need_other_wheel", "Create another wheel first."));
                return;
            }
            int index = others.FindIndex(x => x.Id == s.TargetWheel);
            s.TargetWheel = others[(index + 1) % others.Count].Id;
            RefreshTargetText();
        }

        internal void CaptureStep(int index) => StartCapture(Capture.Step, index);

        internal void ChangeStep(int index, int holdDelta, int waitDelta)
        {
            SlotConfig s = CurrentSlot;
            if (s == null || index < 0 || index >= s.Steps.Count) return;
            KeyStep step = s.Steps[index];
            if (holdDelta != 0) step.HoldMs = Ladder(HoldSteps, step.HoldMs, holdDelta);
            if (waitDelta != 0) step.WaitMs = Ladder(WaitSteps, step.WaitMs, waitDelta);
            RefreshSteps();
        }

        internal void RemoveStep(int index)
        {
            SlotConfig s = CurrentSlot;
            if (s == null || index < 0 || index >= s.Steps.Count) return;
            EndCapture();
            s.Steps.RemoveAt(index);
            RefreshSteps();
        }

        internal void MoveStep(int index, int delta)
        {
            SlotConfig s = CurrentSlot;
            if (s == null) return;
            int other = index + delta;
            if (index < 0 || index >= s.Steps.Count || other < 0 || other >= s.Steps.Count) return;
            KeyStep a = s.Steps[index];
            s.Steps[index] = s.Steps[other];
            s.Steps[other] = a;
            RefreshSteps();
        }

        private static int Ladder(int[] steps, int value, int delta)
        {
            int i = 0;
            while (i < steps.Length - 1 && steps[i] < value) i++;
            i = Math.Max(0, Math.Min(steps.Length - 1, i + delta));
            return steps[i];
        }

        public void ExecuteScaleMinus() => Look(a => a.Scale -= 0.05f);
        public void ExecuteScalePlus() => Look(a => a.Scale += 0.05f);
        public void ExecuteOpacityMinus() => Look(a => a.Opacity -= 0.05f);
        public void ExecuteOpacityPlus() => Look(a => a.Opacity += 0.05f);
        public void ExecuteDimMinus() => Look(a => a.DimBackground -= 0.05f);
        public void ExecuteDimPlus() => Look(a => a.DimBackground += 0.05f);
        public void ExecuteToggleLabels() => Look(a => a.ShowLabels = !a.ShowLabels);
        public void ExecuteToggleTitle() => Look(a => a.ShowTitle = !a.ShowTitle);
        public void ExecuteToggleHelp() => Look(a => a.ShowHelp = !a.ShowHelp);

        private void Look(Action<AppearanceSettings> change)
        {
            change(_config.Appearance);
            _config.Appearance.Normalize();
            RefreshAppearance();
            RefreshPreview();
        }

        public void ExecuteDelayMinus() => General(g => g.ActionDelay -= 0.05f);
        public void ExecuteDelayPlus() => General(g => g.ActionDelay += 0.05f);
        public void ExecuteToggleAlive() => General(g => g.CloseOnDeath = !g.CloseOnDeath);
        public void ExecuteToggleSounds() => General(g => g.PlaySounds = !g.PlaySounds);
        public void ExecuteToggleStartMessage() => General(g => g.ShowStartMessage = !g.ShowStartMessage);
        public void ExecuteCaptureEditorKey() => StartCapture(Capture.EditorKey, -1);

        private void General(Action<GeneralSettings> change)
        {
            change(_config.General);
            _config.General.Normalize();
            RefreshAppearance();
        }

        public void ExecuteSave()
        {
            EndCapture();
            ConfigStore.Save(_config);
            _close(true);
        }

        public void ExecuteCancel()
        {
            EndCapture();
            _close(false);
        }

        public void ExecuteReset()
        {
            if (!_resetArmed)
            {
                _resetArmed = true;
                ResetText = T("crm_reset_confirm", "Click again to reset");
                return;
            }
            _resetArmed = false;
            ResetText = T("crm_reset", "Reset to defaults");
            _config = ConfigStore.CreateDefault();
            _wheelIndex = 0;
            _slotIndex = 0;
            RefreshAll();
            Status(T("crm_reset_done", "Defaults loaded. Save to keep them."));
        }

        public void ExecuteExport()
        {
            try
            {
                TaleWorlds.InputSystem.Input.SetClipboardText(ConfigStore.Export(_config));
                Status(T("crm_exported", "All wheels copied to the clipboard. Share them as text."));
            }
            catch (Exception e)
            {
                Status(e.Message);
            }
        }

        public void ExecuteImport()
        {
            try
            {
                string text = TaleWorlds.InputSystem.Input.GetClipboardText();
                if (string.IsNullOrWhiteSpace(text))
                {
                    Status(T("crm_clipboard_empty", "The clipboard is empty."));
                    return;
                }
                _config = ConfigStore.Import(text);
                _wheelIndex = 0;
                _slotIndex = 0;
                RefreshAll();
                Status(T("crm_imported", "Wheels pasted. Save to keep them."));
            }
            catch (Exception)
            {
                Status(T("crm_import_failed", "The clipboard does not hold a CITADEL: Radial Menu setup."));
            }
        }

        private void StartCapture(Capture what, int step)
        {
            if (what != Capture.EditorKey && CurrentWheel == null) return;
            _capture = what;
            _captureStep = step;
            _captureAge = 0f;
            _captureMods.Clear();
            IsCapturing = true;
            CaptureText = what == Capture.Step
                ? T("crm_capture_step", "Press a key or a combination (Ctrl, Shift, Alt + key). Esc: cancel, Backspace: clear")
                : T("crm_capture_key", "Press the key (hold Ctrl, Shift or Alt for a combination). Esc: cancel, Backspace: clear");
            if (what == Capture.Step) RefreshSteps();
            if (what == Capture.EditorKey) RefreshAppearance();
            if (what == Capture.WheelKey) WheelKeyText = T("crm_press", "Press...");
        }

        private void EndCapture()
        {
            if (_capture == Capture.None) return;
            Capture was = _capture;
            _capture = Capture.None;
            _captureStep = -1;
            IsCapturing = false;
            CaptureText = "";
            if (was == Capture.Step) RefreshSteps();
            if (was == Capture.EditorKey) RefreshAppearance();
            if (was == Capture.WheelKey)
            {
                RefreshWheelList();
                RefreshWheel();
            }
        }

        public void TickCapture(float dt)
        {
            if (_capture == Capture.None) return;
            _captureAge += dt;
            if (_captureAge < 0.15f) return;
            if (KeyInjector.RealPressed(InputKey.Escape))
            {
                EndCapture();
                _escapeConsumed = true;
                return;
            }
            bool clear = KeyInjector.RealPressed(InputKey.BackSpace);
            if (_capture == Capture.Step)
            {
                SlotConfig s = CurrentSlot;
                if (s == null || _captureStep < 0 || _captureStep >= s.Steps.Count)
                {
                    EndCapture();
                    return;
                }
                KeyStep step = s.Steps[_captureStep];
                if (clear)
                {
                    step.Keys = "";
                    EndCapture();
                    return;
                }
                foreach (InputKey m in new[] { InputKey.LeftControl, InputKey.RightControl, InputKey.LeftShift, InputKey.RightShift, InputKey.LeftAlt, InputKey.RightAlt })
                {
                    if (KeyInjector.RealPressed(m) && !_captureMods.Contains(m)) _captureMods.Add(m);
                    if (KeyInjector.RealReleased(m) && _captureMods.Contains(m))
                    {
                        step.Set(_captureMods);
                        EndCapture();
                        return;
                    }
                }
                InputKey key = KeyNames.FirstPressed(false, true);
                if (key == InputKey.Invalid) return;
                var chord = new List<InputKey>();
                foreach (InputKey m in _captureMods)
                    if (KeyInjector.RealDown(m)) chord.Add(m);
                chord.Add(key);
                step.Set(chord);
                EndCapture();
                return;
            }
            if (clear)
            {
                if (_capture == Capture.WheelKey && CurrentWheel != null)
                {
                    CurrentWheel.Key = InputKey.Invalid;
                    CurrentWheel.Modifier = KeyModifier.None;
                }
                EndCapture();
                return;
            }
            InputKey pressed = KeyNames.FirstPressed(false, false);
            if (pressed == InputKey.Invalid) return;
            KeyModifier mod = KeyNames.HeldModifier();
            if (_capture == Capture.WheelKey && CurrentWheel != null)
            {
                CurrentWheel.Key = pressed;
                CurrentWheel.Modifier = mod;
            }
            else if (_capture == Capture.EditorKey)
            {
                _config.General.EditorKey = pressed;
                _config.General.EditorModifier = mod;
            }
            EndCapture();
            WarnConflicts();
        }

        private void WarnConflicts()
        {
            var seen = new Dictionary<string, string>();
            string editor = KeyNames.Combo(_config.General.EditorModifier, _config.General.EditorKey);
            seen[editor] = T("crm_editor", "the editor");
            foreach (WheelConfig w in _config.Wheels)
            {
                if (!w.HasKey) continue;
                string combo = KeyNames.Combo(w.Modifier, w.Key);
                if (seen.TryGetValue(combo, out string other))
                {
                    var t = new TextObject("{=crm_conflict}{KEY} is used by both {A} and {B}.");
                    t.SetTextVariable("KEY", combo);
                    t.SetTextVariable("A", other);
                    t.SetTextVariable("B", w.Name);
                    Status(t.ToString());
                    return;
                }
                seen[combo] = w.Name;
            }
            Status("");
        }
    }
}
