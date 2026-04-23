using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Converters;
using Djohnnie.SolarEdge.ModBus.TCP.Exceptions;
using Djohnnie.SolarEdge.ModBus.TCP.Types;
using NModbus;
using System.Net.Sockets;

namespace Djohnnie.SolarEdge.ModBus.TCP;

public interface IModbusClient : IDisposable
{
    bool IsConnected { get; }
    void Disconnect();
    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task<ushort[]> ReadRawRegistersAsync(ushort startAddress, ushort count, CancellationToken cancellationToken = default);
    Task<TResult?> ReadHoldingRegistersAsync<TResult>(ushort address, CancellationToken cancellationToken = default) where TResult : ModbusType, new();
    Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken = default);
    Task WriteSingleRegisterAsync(ushort address, uint value, CancellationToken cancellationToken = default);
    Task WriteSingleRegisterAsync(ushort address, float value, CancellationToken cancellationToken = default);
}

public class ModbusClient : IModbusClient
{
    private const byte UNIT_IDENTIFIER = 1;

    /// <summary>Maximum number of reconnect attempts before an operation throws.</summary>
    private const int MaxReconnectAttempts = 3;

    /// <summary>Base delay in milliseconds between reconnect attempts (multiplied by attempt number).</summary>
    private const int ReconnectDelayMs = 500;

    private TcpClient? _client;
    private IModbusMaster? _master;

    public string IpAddress { get; init; }
    public int Port { get; init; }
    public int ConnectionTimeout { get; init; }
    public bool IsConnected => _client?.Connected ?? false;

    public ModbusClient(string ipAddress, int port, int connectionTimeout = 10000)
    {
        IpAddress = ipAddress;
        Port = port;
        ConnectionTimeout = connectionTimeout;
    }

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        if (!IsConnected)
        {
            _client = new TcpClient()
            {
                ReceiveTimeout = ConnectionTimeout,
                SendTimeout = ConnectionTimeout,
            };
            await _client.ConnectAsync(IpAddress, Port, cancellationToken);
            var factory = new ModbusFactory();
            _master = factory.CreateMaster(_client);
        }
    }

    public void Disconnect()
    {
        _master?.Dispose();
        _master = null;
        _client?.Dispose();
        _client = null;
    }

    public async Task<TResult?> ReadHoldingRegistersAsync<TResult>(ushort address, CancellationToken cancellationToken = default) where TResult : ModbusType, new()
    {
        await EnsureConnectedAsync(cancellationToken);

        if (SunspecConsts.SunspecDefinitions.ContainsKey(address))
        {
            var sunspecDefinition = SunspecConsts.SunspecDefinitions[address];

            var result = new TResult()
            {
                Address = address,
                Name = sunspecDefinition.Name,
                Description = sunspecDefinition.Description
            };

            var data = await _master!.ReadHoldingRegistersAsync(UNIT_IDENTIFIER, address, result.Size)
                .WaitAsync(cancellationToken);
            result.SetValue(data);

            return result.IsNotImplemented ? null : result;
        }
        else
        {
            var result = new TResult()
            {
                Address = address,
                Name = "Unknown",
                Description = "No description available"
            };

            var data = await _master!.ReadHoldingRegistersAsync(UNIT_IDENTIFIER, address, result.Size)
                .WaitAsync(cancellationToken);
            result.SetValue(data);

            return result.IsNotImplemented ? null : result;
        }
    }

    public async Task<ushort[]> ReadRawRegistersAsync(ushort startAddress, ushort count, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        return await _master!.ReadHoldingRegistersAsync(UNIT_IDENTIFIER, startAddress, count)
            .WaitAsync(cancellationToken);
    }

    public async Task WriteSingleRegisterAsync(ushort address, ushort value, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        await _master!.WriteSingleRegisterAsync(UNIT_IDENTIFIER, address, value)
            .WaitAsync(cancellationToken);
    }

    public async Task WriteSingleRegisterAsync(ushort address, uint value, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        // SolarEdge devices use little-endian word order for multi-register values
        // (low word first, high word second), consistent with how UInt32/Float32 are read back.
        var bytes = BitConverter.GetBytes(value);
        var data = new ushort[2] { BitConverter.ToUInt16(bytes, 0), BitConverter.ToUInt16(bytes, 2) };
        await _master!.WriteMultipleRegistersAsync(UNIT_IDENTIFIER, address, data)
            .WaitAsync(cancellationToken);
    }

    public async Task WriteSingleRegisterAsync(ushort address, float value, CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        // SolarEdge devices use little-endian word order for multi-register values
        // (low word first, high word second), consistent with how Float32 values are read back.
        var bytes = BitConverter.GetBytes(value);
        var data = new ushort[2] { BitConverter.ToUInt16(bytes, 0), BitConverter.ToUInt16(bytes, 2) };
        await _master!.WriteMultipleRegistersAsync(UNIT_IDENTIFIER, address, data)
            .WaitAsync(cancellationToken);
    }

    public void Dispose()
    {
        Disconnect();
    }

    // -------------------------------------------------------------------------
    // Reconnect logic
    // -------------------------------------------------------------------------

    /// <summary>
    /// Ensures the client is connected before an operation.
    /// If the connection has been lost, attempts to reconnect up to
    /// <see cref="MaxReconnectAttempts"/> times with linear back-off before throwing
    /// <see cref="ModbusClientNotConnectedException"/>.
    /// </summary>
    private async Task EnsureConnectedAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (IsConnected)
            return;

        // Clean up any stale connection state before attempting to reconnect.
        Disconnect();

        Exception? lastException = null;

        for (int attempt = 1; attempt <= MaxReconnectAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await ConnectAsync(cancellationToken);
                return;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                lastException = ex;

                if (attempt < MaxReconnectAttempts)
                    await Task.Delay(ReconnectDelayMs * attempt, cancellationToken);
            }
        }

        throw new ModbusClientNotConnectedException(lastException);
    }
}
