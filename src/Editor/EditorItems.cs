using System;
using TaleWorlds.Library;

namespace CitadelRadialMenu.Editor
{
    public sealed class ChoiceVM : CrmViewModel
    {
        private readonly Action<ChoiceVM> _onSelect;
        private string _text = "", _sprite = "";
        private bool _isSelected;
        private Color _color = Color.White;

        public ChoiceVM(int index, Action<ChoiceVM> onSelect)
        {
            Index = index;
            _onSelect = onSelect;
        }

        public int Index { get; }

        public string Key { get; set; } = "";

        [DataSourceProperty] public string Text { get => _text; set => Set(ref _text, value ?? "", nameof(Text)); }
        [DataSourceProperty] public string Sprite
        {
            get => _sprite;
            set
            {
                Set(ref _sprite, value ?? "", nameof(Sprite));
                OnPropertyChangedWithValue(HasSprite, nameof(HasSprite));
            }
        }
        [DataSourceProperty] public bool HasSprite => !string.IsNullOrEmpty(_sprite);
        [DataSourceProperty] public bool IsSelected { get => _isSelected; set => Set(ref _isSelected, value, nameof(IsSelected)); }
        [DataSourceProperty] public Color Color { get => _color; set => Set(ref _color, value, nameof(Color)); }

        public void ExecuteSelect() => _onSelect?.Invoke(this);
    }

    public sealed class StepVM : CrmViewModel
    {
        private readonly EditorVM _owner;
        private string _indexText = "", _keysText = "", _holdText = "", _waitText = "";
        private bool _isCapturing;

        public StepVM(EditorVM owner, int index)
        {
            _owner = owner;
            Index = index;
        }

        public int Index { get; }

        [DataSourceProperty] public string IndexText { get => _indexText; set => Set(ref _indexText, value, nameof(IndexText)); }
        [DataSourceProperty] public string KeysText { get => _keysText; set => Set(ref _keysText, value, nameof(KeysText)); }
        [DataSourceProperty] public string HoldText { get => _holdText; set => Set(ref _holdText, value, nameof(HoldText)); }
        [DataSourceProperty] public string WaitText { get => _waitText; set => Set(ref _waitText, value, nameof(WaitText)); }
        [DataSourceProperty] public bool IsCapturing { get => _isCapturing; set => Set(ref _isCapturing, value, nameof(IsCapturing)); }

        public void ExecuteCapture() => _owner.CaptureStep(Index);
        public void ExecuteHoldMinus() => _owner.ChangeStep(Index, -1, 0);
        public void ExecuteHoldPlus() => _owner.ChangeStep(Index, 1, 0);
        public void ExecuteWaitMinus() => _owner.ChangeStep(Index, 0, -1);
        public void ExecuteWaitPlus() => _owner.ChangeStep(Index, 0, 1);
        public void ExecuteRemove() => _owner.RemoveStep(Index);
        public void ExecuteUp() => _owner.MoveStep(Index, -1);
    }
}
