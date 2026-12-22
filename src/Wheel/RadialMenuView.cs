using System;
using System.Collections.Generic;
using CitadelRadialMenu.Actions;
using CitadelRadialMenu.Config;
using CitadelRadialMenu.Editor;
using CitadelRadialMenu.Input;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace CitadelRadialMenu.Wheel
{
    public sealed class RadialMenuView : MissionView
    {
        private const int HoverNone = -2;
        private const int HoverCenter = -1;
        private const float CenterRadius = 72f;

        private readonly Stack<WheelConfig> _history = new Stack<WheelConfig>();
        private GauntletLayer _layer;
        private WheelVM _vm;
        private WheelConfig _wheel;
        private InputKey _holdKey = InputKey.Invalid;
        private bool _holding;
        private int _hover = HoverNone;
        private EditorScreen _editor;
        private int _lastTick = -1;

        public static RadialMenuView Current { get; private set; }

        public bool IsOpen => _layer != null;

        public bool IsEditorOpen => _editor != null && _editor.IsOpen;

        private static RadialMenuView _pending;
        private bool _announced;
        private float _blockedMessageUntil;

        public static void Install(Mission mission)
        {
            var view = new RadialMenuView();
            MissionScreen screen = ScreenFor(mission);
            if (screen != null)
            {
                screen.AddMissionView(view);
                Debug.Print("[CTLD_RadialMenu] Wheel view added to the mission screen.");
            }
            else
            {
                mission.AddMissionBehavior(view);
                _pending = view;
                Debug.Print("[CTLD_RadialMenu] Mission screen not ready; the wheel view will be registered later.");
            }
        }

        public static void RegisterPending()
        {
            RadialMenuView view = _pending;
            if (view == null) return;
            if (view.Mission == null || view.Mission != Mission.Current)
            {
                _pending = null;
                return;
            }
            if (view.MissionScreen != null)
            {
                _pending = null;
                return;
            }
            MissionScreen screen = ScreenFor(view.Mission);
            if (screen == null) return;
            _pending = null;
            screen.RegisterView(view);
            view.OnMissionScreenInitialize();
            Debug.Print("[CTLD_RadialMenu] Wheel view registered late.");
        }

        private static MissionScreen ScreenFor(Mission mission)
        {
            if (mission == null) return null;
            if (MissionState.Current?.Handler is MissionScreen fromState && fromState.Mission == mission) return fromState;
            if (ScreenManager.TopScreen is MissionScreen top && top.Mission == mission) return top;
            return null;
        }

        private void Announce(RadialConfig config)
        {
            if (_announced || MissionScreen == null || MissionScreen.SceneLayer == null) return;
            _announced = true;
            if (!config.General.ShowStartMessage) return;
            var keys = new List<string>();
            foreach (WheelConfig w in config.Wheels)
                if (w.Enabled && w.HasKey) keys.Add(KeyNames.Combo(w.Modifier, w.Key) + " = " + w.Name);
            var text = new TextObject("{=crm_active}CITADEL: Radial Menu is active. {WHEELS}. {EDITOR} = editor.");
            text.SetTextVariable("WHEELS", keys.Count > 0 ? string.Join(", ", keys) : new TextObject("{=crm_no_keys}No wheel has a key yet").ToString());
            text.SetTextVariable("EDITOR", KeyNames.Combo(config.General.EditorModifier, config.General.EditorKey));
            InformationManager.DisplayMessage(new InformationMessage(text.ToString(), Color.FromUint(0xFFCDA860)));
        }

        private void Blocked(string id, string text)
        {
            float now = (float)Environment.TickCount / 1000f;
            if (now < _blockedMessageUntil) return;
            _blockedMessageUntil = now + 2f;
            InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=" + id + "}" + text).ToString(), Color.FromUint(0xFFD9A066)));
        }

        public override void OnMissionScreenInitialize()
        {
            base.OnMissionScreenInitialize();
            Current = this;
        }

        public override void OnMissionScreenFinalize()
        {
            Close();
            _editor?.Close(false);
            _editor = null;
            if (Current == this) Current = null;
            base.OnMissionScreenFinalize();
        }

        public override void OnMissionScreenTick(float dt)
        {
            base.OnMissionScreenTick(dt);
            if (_lastTick == KeyInjector.TickCount) return;
            _lastTick = KeyInjector.TickCount;
            if (Current == null) Current = this;
            try
            {
                RadialConfig config = ConfigStore.Current;
                UpdateEdges(config);
                if (IsEditorOpen)
                {
                    _editor.Tick(dt);
                    return;
                }
                Announce(config);
                if (!IsOpen)
                {
                    if (CanUseInput() && Combo(config.General.EditorModifier, config.General.EditorKey))
                    {
                        OpenEditor();
                        return;
                    }
                    WheelConfig wheel = PressedWheel(config);
                    if (wheel != null && CanOpen(wheel, config, true)) Open(wheel);
                    return;
                }
                TickOpen(config);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Wheel tick failed: " + e.Message);
                Close();
            }
        }

        public void OpenEditor()
        {
            Close();
            if (MissionScreen == null) return;
            _editor = new EditorScreen(MissionScreen);
            _editor.Open();
        }

        private void TickOpen(RadialConfig config)
        {
            if (config.General.CloseOnDeath && !AgentAlive())
            {
                Close();
                return;
            }
            UpdateHover();
            if (Combo(config.General.EditorModifier, config.General.EditorKey))
            {
                OpenEditor();
                return;
            }
            if (KeyInjector.RealPressed(InputKey.Escape))
            {
                Close();
                return;
            }
            if (_holding)
            {
                if (!KeyInjector.RealDown(_holdKey))
                {
                    _holding = false;
                    if (_hover >= 0) Activate(_hover, true);
                    else Close();
                    return;
                }
            }
            else if (_holdKey != InputKey.Invalid && _edges.Contains(_holdKey))
            {
                Close();
                return;
            }
            InputContext input = _layer.Input;
            if (input.IsKeyReleased(InputKey.RightMouseButton))
            {
                Back();
                return;
            }
            if (!input.IsKeyReleased(InputKey.LeftMouseButton)) return;
            if (_hover == HoverCenter) Back();
            else if (_hover >= 0) Activate(_hover, false);
        }

        private WheelConfig PressedWheel(RadialConfig config)
        {
            if (!CanUseInput()) return null;
            WheelConfig best = null;
            foreach (WheelConfig w in config.Wheels)
            {
                if (!w.Enabled || !w.HasKey || !Combo(w.Modifier, w.Key)) continue;
                if (best == null || (best.Modifier == KeyModifier.None && w.Modifier != KeyModifier.None)) best = w;
            }
            return best;
        }

        private bool CanUseInput()
        {
            if (MissionScreen == null || MissionScreen.SceneLayer == null || MissionScreen.IsPhotoModeEnabled) return false;
            ScreenLayer focused = ScreenManager.FocusedLayer;
            if (focused == null || focused == MissionScreen.SceneLayer) return true;
            if (focused.IsFocusedOnInput()) return false;
            return (focused.InputRestrictions.InputUsageMask & InputUsageMask.Keyboardkeys) == 0;
        }

        private readonly Dictionary<InputKey, bool> _wasDown = new Dictionary<InputKey, bool>();
        private readonly HashSet<InputKey> _edges = new HashSet<InputKey>();

        private void UpdateEdges(RadialConfig config)
        {
            _edges.Clear();
            Track(config.General.EditorKey);
            foreach (WheelConfig w in config.Wheels) Track(w.Key);
        }

        private void Track(InputKey key)
        {
            if (key == InputKey.Invalid) return;
            bool down = KeyInjector.RealDown(key);
            _wasDown.TryGetValue(key, out bool before);
            if (KeyInjector.RealPressed(key) || (down && !before)) _edges.Add(key);
            _wasDown[key] = down;
        }

        private bool Combo(KeyModifier modifier, InputKey key) =>
            key != InputKey.Invalid && _edges.Contains(key) && KeyNames.ModifierDown(modifier) && !KeyNames.OtherModifierDown(modifier);

        private bool AgentAlive() => Mission?.MainAgent != null && Mission.MainAgent.IsActive();

        private bool Available(WheelConfig w)
        {
            Agent me = Mission?.MainAgent;
            switch (w.Availability)
            {
                case Availability.OnFoot: return me != null && me.IsActive() && !me.HasMount;
                case Availability.Mounted: return me != null && me.IsActive() && me.HasMount;
                default: return true;
            }
        }

        private bool CanOpen(WheelConfig w, RadialConfig config, bool explain)
        {
            if (config.General.CloseOnDeath && !AgentAlive())
            {
                if (explain) Blocked("crm_need_alive", "The radial menu opens while your character is alive. You can change this in the editor.");
                return false;
            }
            if (!Available(w))
            {
                if (explain)
                {
                    if (w.Availability == Availability.OnFoot) Blocked("crm_need_foot", "This wheel can only be used on foot.");
                    else Blocked("crm_need_mount", "This wheel can only be used while mounted.");
                }
                return false;
            }
            return true;
        }

        private void Open(WheelConfig wheel)
        {
            try
            {
                _vm = new WheelVM();
                _layer = new GauntletLayer("CitadelRadialWheel", 900, false);
                _layer.LoadMovie("CitadelRadialWheel", _vm);
                _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.Mouse);
                MissionScreen.AddLayer(_layer);
                _history.Clear();
                _holdKey = wheel.Key;
                _holding = wheel.Mode == OpenMode.Hold;
                Show(wheel);
                PlaySound("event:/ui/default");
                Debug.Print("[CTLD_RadialMenu] Wheel opened: " + wheel.Name);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Wheel could not be opened: " + e.Message);
                Close();
            }
        }

        public void Close()
        {
            if (_layer == null) return;
            try
            {
                _layer.InputRestrictions.ResetInputRestrictions();
                MissionScreen?.RemoveLayer(_layer);
            }
            catch (Exception)
            {
            }
            _layer = null;
            _vm = null;
            _wheel = null;
            _history.Clear();
            _hover = HoverNone;
            _holding = false;
        }

        private void Show(WheelConfig wheel)
        {
            _wheel = wheel;
            _hover = HoverNone;
            RadialConfig config = ConfigStore.Current;
            _vm.Build(wheel, config.Appearance, _history.Count > 0);
            _vm.SetHover(HoverNone);
            _vm.HoverText = "";
            _vm.HelpText = HelpText(config);
        }

        private string HelpText(RadialConfig config)
        {
            string editor = KeyNames.Combo(config.General.EditorModifier, config.General.EditorKey);
            TextObject text = _holding
                ? new TextObject("{=crm_help_hold}Release {KEY}: choose   Left click: open   Right click: back   {EDITOR}: edit")
                : new TextObject("{=crm_help_toggle}Left click: choose   Right click: back   {KEY} / Esc: close   {EDITOR}: edit");
            text.SetTextVariable("KEY", KeyNames.Combo(_wheel.Modifier, _wheel.Key));
            text.SetTextVariable("EDITOR", editor);
            return text.ToString();
        }

        private void Activate(int index, bool fromRelease)
        {
            if (_wheel == null || index < 0 || index >= _wheel.SlotCount) return;
            SlotConfig slot = _wheel.Slots[index];
            if (slot.IsEmpty)
            {
                if (fromRelease) Close();
                return;
            }
            if (slot.Action == SlotAction.OpenWheel)
            {
                WheelConfig target = ConfigStore.Current.FindWheel(slot.TargetWheel);
                if (target == null || target == _wheel)
                {
                    if (fromRelease) Close();
                    return;
                }
                _holding = false;
                _history.Push(_wheel);
                Show(target);
                PlaySound("event:/ui/default");
                return;
            }
            Close();
            PlaySound("event:/ui/default");
            ActionRunner.Run(slot, ConfigStore.Current.General.ActionDelay);
        }

        private void Back()
        {
            if (_history.Count == 0)
            {
                Close();
                return;
            }
            Show(_history.Pop());
        }

        private void UpdateHover()
        {
            int hover = HoverSlot(_wheel.SlotCount, ConfigStore.Current.Appearance.Scale);
            if (hover == _hover) return;
            _hover = hover;
            _vm.SetHover(hover);
            if (hover == HoverCenter)
                _vm.HoverText = _history.Count > 0 ? new TextObject("{=crm_back}Back").ToString() : new TextObject("{=crm_close}Close").ToString();
            else if (hover >= 0 && hover < _wheel.SlotCount)
                _vm.HoverText = Describe(_wheel.Slots[hover]);
            else
                _vm.HoverText = "";
        }

        internal static string Describe(SlotConfig slot)
        {
            if (slot.IsEmpty) return "";
            if (!string.IsNullOrEmpty(slot.Label)) return slot.Label;
            switch (slot.Action)
            {
                case SlotAction.Chat: return slot.ChatText;
                case SlotAction.Keys: return slot.Steps.Count > 0 ? KeyNames.Chord(slot.Steps[0].Parse()) : "";
                case SlotAction.OpenWheel: return ConfigStore.Current.FindWheel(slot.TargetWheel)?.Name ?? "";
                case SlotAction.Order: return GameActions.FindOrder(slot.Order).Display + " (" + GameActions.TargetName(slot.OrderTarget) + ")";
                case SlotAction.Console: return slot.ConsoleCommand;
                case SlotAction.Function: return GameActions.FindFunction(slot.Function).Display;
                default: return "";
            }
        }

        private static int HoverSlot(int slots, float scale)
        {
            Vec2 mouse = TaleWorlds.InputSystem.Input.MousePositionRanged;
            float width = Screen.RealScreenResolutionWidth, height = Screen.RealScreenResolutionHeight;
            if (width < 1f || height < 1f) return HoverNone;
            float dx = (mouse.x - 0.5f) * width, dy = (mouse.y - 0.5f) * height;
            float centre = CenterRadius * scale * height / 1080f;
            if (dx * dx + dy * dy < centre * centre) return HoverCenter;
            double angle = Math.Atan2(dx, -dy);
            if (angle < 0) angle += Math.PI * 2;
            double step = Math.PI * 2 / slots;
            return (int)Math.Round(angle / step) % slots;
        }

        internal static void PlaySound(string name)
        {
            if (!ConfigStore.Current.General.PlaySounds) return;
            try
            {
                SoundEvent.PlaySound2D(name);
            }
            catch (Exception)
            {
            }
        }
    }
}
