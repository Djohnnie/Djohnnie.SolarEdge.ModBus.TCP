using Djohnnie.SolarEdge.ModBus.TCP.Model;

namespace Djohnnie.SolarEdge.ModBus.TCP;

/// <summary>
/// High-level SDK façade for a SolarEdge inverter accessible over MODBUS TCP.
/// Reads are performed in optimised batches; scale factors are applied internally.
/// All model properties are nullable — check <c>HasErrors</c> on each result for
/// partial-read diagnostics.
/// </summary>
public interface ISolarEdgeClient : IAsyncDisposable
{
    /// <summary><c>true</c> when the underlying TCP connection is established.</summary>
    bool IsConnected { get; }

    /// <summary>Establishes the TCP connection to the inverter.</summary>
    Task ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>Closes the TCP connection without disposing the client.</summary>
    void Disconnect();

    /// <summary>
    /// Reads the SunSpec common block (manufacturer, model, serial, firmware, address).
    /// </summary>
    Task<InverterCommonData> GetInverterCommonDataAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads all real-time AC/DC measurements and inverter status registers.
    /// </summary>
    Task<InverterMeasurements> GetInverterMeasurementsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads meter data from the Meter 1 revenue-grade meter model block.
    /// </summary>
    Task<MeterData> GetMeterDataAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads all registers for the specified battery.
    /// </summary>
    /// <param name="batteryIndex">1-based battery index (1 or 2).</param>
    Task<BatteryData> GetBatteryDataAsync(int batteryIndex = 1, CancellationToken cancellationToken = default);
}

/// <inheritdoc cref="ISolarEdgeClient"/>
public sealed class SolarEdgeClient : ISolarEdgeClient
{
    private readonly IModbusClient _modbusClient;
    private readonly IBatchReader _batchReader;

    /// <inheritdoc/>
    public bool IsConnected => _modbusClient.IsConnected;

    /// <summary>
    /// Creates a new <see cref="SolarEdgeClient"/> that connects to the inverter at
    /// <paramref name="ipAddress"/>:<paramref name="port"/>.
    /// </summary>
    public SolarEdgeClient(string ipAddress, int port = 1502, int connectionTimeoutMs = 10_000)
    {
        _modbusClient = new ModbusClient(ipAddress, port, connectionTimeoutMs);
        _batchReader = new BatchReader(_modbusClient);
    }

    /// <summary>
    /// Creates a <see cref="SolarEdgeClient"/> wrapping existing client instances,
    /// useful for testing or custom DI configurations.
    /// </summary>
    public SolarEdgeClient(IModbusClient modbusClient, IBatchReader batchReader)
    {
        _modbusClient = modbusClient;
        _batchReader = batchReader;
    }

    /// <inheritdoc/>
    public Task ConnectAsync(CancellationToken cancellationToken = default)
        => _modbusClient.ConnectAsync(cancellationToken);

    /// <inheritdoc/>
    public void Disconnect() => _modbusClient.Disconnect();

    /// <inheritdoc/>
    public async Task<InverterCommonData> GetInverterCommonDataAsync(
        CancellationToken cancellationToken = default)
    {
        var batch = await _batchReader.ReadBatchAsync(
            InverterCommonData.RequiredRegisters, cancellationToken);
        return InverterCommonData.FromBatch(batch);
    }

    /// <inheritdoc/>
    public async Task<InverterMeasurements> GetInverterMeasurementsAsync(
        CancellationToken cancellationToken = default)
    {
        var batch = await _batchReader.ReadBatchAsync(
            InverterMeasurements.RequiredRegisters, cancellationToken);
        return InverterMeasurements.FromBatch(batch);
    }

    /// <inheritdoc/>
    public async Task<MeterData> GetMeterDataAsync(
        CancellationToken cancellationToken = default)
    {
        var batch = await _batchReader.ReadBatchAsync(
            MeterData.RequiredRegisters, cancellationToken);
        return MeterData.FromBatch(batch);
    }

    /// <inheritdoc/>
    public async Task<BatteryData> GetBatteryDataAsync(
        int batteryIndex = 1,
        CancellationToken cancellationToken = default)
    {
        if (batteryIndex is < 1 or > 2)
            throw new ArgumentOutOfRangeException(nameof(batteryIndex), batteryIndex,
                "batteryIndex must be 1 or 2.");

        var batch = await _batchReader.ReadBatchAsync(
            BatteryData.RequiredRegisters(batteryIndex), cancellationToken);
        return BatteryData.FromBatch(batch, batteryIndex);
    }

    /// <inheritdoc/>
    public ValueTask DisposeAsync()
    {
        _modbusClient.Dispose();
        return ValueTask.CompletedTask;
    }
}
