namespace Djohnnie.SolarEdge.ModBus.TCP.Types;

public class Int32 : ModbusType
{
    private int _value;

    public override ushort Size => 2;

    public int Value => _value;

    // SunSpec sentinel: 0x80000000 (int.MinValue) means "not implemented".
    public override bool IsNotImplemented => _value == int.MinValue;

    internal void SetValue(int value)
    {
        _value = value;
    }

    public override string ToString()
    {
        return $"{Value}";
    }
}