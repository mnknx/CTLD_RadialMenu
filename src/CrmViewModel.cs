using TaleWorlds.Library;

namespace CitadelRadialMenu
{
    public abstract class CrmViewModel : ViewModel
    {
        protected void Set(ref string field, string value, string name)
        {
            value = value ?? "";
            if (field == value) return;
            field = value;
            OnPropertyChangedWithValue(value, name);
        }

        protected void Set(ref bool field, bool value, string name)
        {
            if (field == value) return;
            field = value;
            OnPropertyChangedWithValue(value, name);
        }

        protected void Set(ref int field, int value, string name)
        {
            if (field == value) return;
            field = value;
            OnPropertyChangedWithValue(value, name);
        }

        protected void Set(ref float field, float value, string name)
        {
            if (field.Equals(value)) return;
            field = value;
            OnPropertyChangedWithValue(value, name);
        }

        protected void Set(ref Color field, Color value, string name)
        {
            if (field == value) return;
            field = value;
            OnPropertyChangedWithValue(value, name);
        }
    }
}
