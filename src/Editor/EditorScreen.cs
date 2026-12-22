using System;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace CitadelRadialMenu.Editor
{
    public sealed class EditorScreen
    {
        private readonly MissionScreen _screen;
        private const int LayerOrder = 1000;

        private GauntletLayer _layer;
        private EditorVM _vm;
        private float _focusCheck;
        private bool _focusWarned;

        public EditorScreen(MissionScreen screen)
        {
            _screen = screen;
        }

        public bool IsOpen => _layer != null;

        public void Open()
        {
            if (_layer != null || _screen == null) return;
            try
            {
                _vm = new EditorVM(saved => Close(saved));
                _layer = new GauntletLayer("CitadelRadialEditor", LayerOrder, false);
                _layer.LoadMovie("CitadelRadialEditor", _vm);
                _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
                _layer.IsFocusLayer = true;
                _screen.AddLayer(_layer);
                ScreenManager.TrySetFocus(_layer);
                Debug.Print("[CTLD_RadialMenu] Editor opened.");
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Editor could not be opened: " + e.Message);
                Close(false);
            }
        }

        public void Close(bool saved)
        {
            if (_layer == null) return;
            try
            {
                _layer.InputRestrictions.ResetInputRestrictions();
                _layer.IsFocusLayer = false;
                ScreenManager.TryLoseFocus(_layer);
                _screen.RemoveLayer(_layer);
            }
            catch (Exception)
            {
            }
            _layer = null;
            _vm?.OnFinalize();
            _vm = null;
        }

        private void KeepFocus(float dt)
        {
            _focusCheck -= dt;
            if (_focusCheck > 0f || _layer == null) return;
            _focusCheck = 0.25f;
            ScreenLayer focused = ScreenManager.FocusedLayer;
            if (focused == _layer) return;
            if (!_focusWarned)
            {
                _focusWarned = true;
                Debug.Print("[CTLD_RadialMenu] Another layer took the input focus from the editor (" + (focused?.GetType().Name ?? "none") + "); taking it back.");
            }
            _layer.IsFocusLayer = true;
            ScreenManager.TrySetFocus(_layer);
            _layer.InputRestrictions.SetInputRestrictions(true, InputUsageMask.All);
        }

        public void Tick(float dt)
        {
            if (_vm == null) return;
            try
            {
                KeepFocus(dt);
                if (!_vm.IsCapturingKey && Input.KeyInjector.RealPressed(TaleWorlds.InputSystem.InputKey.Escape))
                {
                    Close(false);
                    return;
                }
                _vm.TickCapture(dt);
            }
            catch (Exception e)
            {
                Debug.Print("[CTLD_RadialMenu] Editor tick failed: " + e.Message);
            }
        }
    }
}
