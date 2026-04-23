namespace Djohnnie.SolarEdge.ModBus.TCP.Exceptions;

public class ModbusClientException : Exception
{
    public ModbusClientException() { }
    public ModbusClientException(string message) : base(message) { }
    public ModbusClientException(string message, Exception innerException) : base(message, innerException) { }
}
