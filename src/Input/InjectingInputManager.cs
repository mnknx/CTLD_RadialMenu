using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace CitadelRadialMenu.Input
{
    internal sealed class InjectingInputManager : IInputManager
    {
        public InjectingInputManager(IInputManager inner)
        {
            Inner = inner;
        }

        public IInputManager Inner { get; }

        public bool IsKeyPressed(InputKey key) => Inner.IsKeyPressed(key) || KeyInjector.InjectedPressed(key);

        public bool IsKeyDown(InputKey key) => Inner.IsKeyDown(key) || KeyInjector.InjectedDown(key);

        public bool IsKeyDownImmediate(InputKey key) => Inner.IsKeyDownImmediate(key) || KeyInjector.InjectedDown(key);

        public bool IsKeyReleased(InputKey key) => Inner.IsKeyReleased(key) || KeyInjector.InjectedReleased(key);

        public float GetMousePositionX() => Inner.GetMousePositionX();

        public float GetMousePositionY() => Inner.GetMousePositionY();

        public float GetMouseScrollValue() => Inner.GetMouseScrollValue();

        public TaleWorlds.InputSystem.Input.ControllerTypes GetControllerType() => Inner.GetControllerType();

        public bool IsMouseActive() => Inner.IsMouseActive();

        public bool IsControllerConnected() => Inner.IsControllerConnected();

        public bool IsAnyTouchActive() => Inner.IsAnyTouchActive();

        public void PressKey(InputKey key) => Inner.PressKey(key);

        public void ClearKeys() => Inner.ClearKeys();

        public int GetVirtualKeyCode(InputKey key) => Inner.GetVirtualKeyCode(key);

        public void SetClipboardText(string text) => Inner.SetClipboardText(text);

        public string GetClipboardText() => Inner.GetClipboardText();

        public float GetMouseMoveX() => Inner.GetMouseMoveX();

        public float GetMouseMoveY() => Inner.GetMouseMoveY();

        public float GetNormalizedMouseMoveX() => Inner.GetNormalizedMouseMoveX();

        public float GetNormalizedMouseMoveY() => Inner.GetNormalizedMouseMoveY();

        public float GetGyroX() => Inner.GetGyroX();

        public float GetGyroY() => Inner.GetGyroY();

        public float GetGyroZ() => Inner.GetGyroZ();

        public float GetMouseSensitivity() => Inner.GetMouseSensitivity();

        public float GetMouseDeltaZ() => Inner.GetMouseDeltaZ();

        public void UpdateKeyData(byte[] keyData) => Inner.UpdateKeyData(keyData);

        public Vec2 GetKeyState(InputKey key) => Inner.GetKeyState(key);

        public Vec2 GetResolution() => Inner.GetResolution();

        public Vec2 GetDesktopResolution() => Inner.GetDesktopResolution();

        public void SetCursorPosition(int x, int y) => Inner.SetCursorPosition(x, y);

        public void SetCursorFriction(float frictionValue) => Inner.SetCursorFriction(frictionValue);

        public InputKey[] GetClickKeys() => Inner.GetClickKeys();

        public void SetRumbleEffect(float[] lowFrequencyLevels, float[] lowFrequencyDurations, int numLowFrequencyElements,
            float[] highFrequencyLevels, float[] highFrequencyDurations, int numHighFrequencyElements) =>
            Inner.SetRumbleEffect(lowFrequencyLevels, lowFrequencyDurations, numLowFrequencyElements, highFrequencyLevels,
                highFrequencyDurations, numHighFrequencyElements);

        public void SetTriggerFeedback(byte leftTriggerPosition, byte leftTriggerStrength, byte rightTriggerPosition, byte rightTriggerStrength) =>
            Inner.SetTriggerFeedback(leftTriggerPosition, leftTriggerStrength, rightTriggerPosition, rightTriggerStrength);

        public void SetTriggerWeaponEffect(byte leftStartPosition, byte leftEnd_position, byte leftStrength, byte rightStartPosition,
            byte rightEndPosition, byte rightStrength) =>
            Inner.SetTriggerWeaponEffect(leftStartPosition, leftEnd_position, leftStrength, rightStartPosition, rightEndPosition, rightStrength);

        public void SetTriggerVibration(float[] leftTriggerAmplitudes, float[] leftTriggerFrequencies, float[] leftTriggerDurations,
            int numLeftTriggerElements, float[] rightTriggerAmplitudes, float[] rightTriggerFrequencies, float[] rightTriggerDurations,
            int numRightTriggerElements) =>
            Inner.SetTriggerVibration(leftTriggerAmplitudes, leftTriggerFrequencies, leftTriggerDurations, numLeftTriggerElements,
                rightTriggerAmplitudes, rightTriggerFrequencies, rightTriggerDurations, numRightTriggerElements);

        public void SetLightbarColor(float red, float green, float blue) => Inner.SetLightbarColor(red, green, blue);
    }
}
