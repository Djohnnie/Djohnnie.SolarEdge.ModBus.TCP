namespace Djohnnie.SolarEdge.ModBus.TCP.Types;

public class Int16 : ModbusType
{
    private short _value;

    public override ushort Size => 1;

    public short Value => _value;

    // SunSpec sentinel: 0x8000 (-32768) means "not implemented".
    public override bool IsNotImplemented => _value == unchecked((short)0x8000);

    internal void SetValue(short value)
    {
        _value = value;
    }

    public override string ToString()
    {
        return $"{Value}";
    }
}