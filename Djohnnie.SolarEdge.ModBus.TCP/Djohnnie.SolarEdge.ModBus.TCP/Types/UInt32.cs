namespace Djohnnie.SolarEdge.ModBus.TCP.Types;

public class UInt32 : ModbusType
{
    private uint _value;

    public override ushort Size => 2;

    public uint Value => _value;

    // SunSpec sentinel: 0xFFFFFFFF (uint.MaxValue) means "not implemented".
    public override bool IsNotImplemented => _value == uint.MaxValue;

    internal void SetValue(uint value)
    {
        _value = value;
    }

    public override string ToString()
    {
        return $"{Value}";
    }
}