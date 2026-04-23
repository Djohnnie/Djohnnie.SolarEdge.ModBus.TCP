namespace Djohnnie.SolarEdge.ModBus.TCP.Exceptions;

public class ModbusClientNotConnectedException : ModbusClientException
{
    public ModbusClientNotConnectedException()
        : base("The MODBUS client is not connected. Call ConnectAsync first, or the connection was lost and could not be re-established.") { }

    public ModbusClientNotConnectedException(Exception? innerException)
        : base("The MODBUS client is not connected and could not reconnect.", innerException!) { }
}
