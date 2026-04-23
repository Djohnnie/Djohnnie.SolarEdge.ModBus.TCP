namespace Djohnnie.SolarEdge.ModBus.TCP.Types;

public class ModbusType
{
    public string Name { get; init; }
    public ushort Address { get; init; }
    public virtual ushort Size { get; }
    public string Description { get; init; }

    /// <summary>
    /// Returns <c>true</c> when the register contains the SunSpec "not implemented"
    /// sentinel for its type, meaning the device does not support this register.
    /// Override in each concrete type to check the appropriate sentinel value.
    /// </summary>
    public virtual bool IsNotImplemented => false;
}