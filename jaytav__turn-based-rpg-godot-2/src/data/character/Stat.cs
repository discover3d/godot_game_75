using Godot;

public partial class Stat : Resource
{
    [Signal]
    public delegate void ValueUpdatedEventHandler(int value);

    [Signal]
    public delegate void MinimumValueUpdatedEventHandler(int value);

    [Signal]
    public delegate void MaximumValueUpdatedEventHandler(int value);

    [Export]
    public int Value
    {
        get { return _value; }
        set { setValue(value); }
    }

    [Export]
    public int MinimumValue
    {
        get { return _minimumValue; }
        set { setMinimumValue(value); }
    }

    [Export]
    public int MaximumValue
    {
        get { return _maximumValue; }
        set { setMaximumValue(value); }
    }

    private int _value;
    private int _minimumValue;
    private int _maximumValue;

    private void setValue(int value)
    {
        value = Mathf.Clamp(value, MinimumValue, MaximumValue);

        if (Value == value)
        {
            return;
        }

        _value = value;
        EmitSignal(nameof(ValueUpdated), Value);
    }

    private void setMinimumValue(int value)
    {
        if (MinimumValue == value)
        {
            return;
        }

        _minimumValue = value;
        EmitSignal(nameof(MinimumValueUpdated), Value);
    }

    private void setMaximumValue(int value)
    {
        if (MaximumValue == value)
        {
            return;
        }

        _maximumValue = value;
        EmitSignal(nameof(MaximumValueUpdated), Value);
    }
}
