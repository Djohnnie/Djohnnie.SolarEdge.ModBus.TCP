namespace Djohnnie.SolarEdge.ModBus.TCP.Types;

public class UInt16 : ModbusType
{
    private ushort _value;

    public override ushort Size => 1;

    public ushort Value => _value;

    // SunSpec sentinel: 0xFFFF (65535) means "not implemented".
    public override bool IsNotImplemented => _value == 0xFFFF;

    internal void SetValue(ushort value)
    {
        _value = value;
    }

    public override string ToString()
    {
        return $"{Value}";
    }
}