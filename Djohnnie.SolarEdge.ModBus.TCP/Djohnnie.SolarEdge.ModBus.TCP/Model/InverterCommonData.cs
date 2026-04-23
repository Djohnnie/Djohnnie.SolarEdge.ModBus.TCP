using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Identifies and describes the SolarEdge inverter: manufacturer, model, firmware
/// version, serial number and MODBUS device address from the SunSpec common block
/// (registers 40000–40068).
/// </summary>
public sealed class InverterCommonData
{
    /// <summary>SunSpec magic identifier. Should equal 0x53756E53 ("SunS").</summary>
    public uint? SunSpecId { get; private set; }

    /// <summary>Manufacturer name. Registered value: "SolarEdge".</summary>
    public string? Manufacturer { get; private set; }

    /// <summary>Inverter model, e.g. "SE5000".</summary>
    public string? Model { get; private set; }

    /// <summary>CPU firmware version, e.g. "0002.0611".</summary>
    public string? Version { get; private set; }

    /// <summary>Inverter serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>MODBUS device address.</summary>
    public ushort? DeviceAddress { get; private set; }

    /// <summary>
    /// <c>true</c> if one or more registers could not be read from the device.
    /// Individual properties that could not be populated will be <c>null</c>.
    /// </summary>
    public bool HasErrors { get; private set; }

    private InverterCommonData() { }

    internal static IReadOnlyList<SunspecDefinition> RequiredRegisters { get; } =
        ScaleHelper.DefinitionsFor(
            SunspecConsts.SunSpec_ID,
            SunspecConsts.C_Manufacturer,
            SunspecConsts.C_Model,
            SunspecConsts.C_Version,
            SunspecConsts.C_SerialNumber,
            SunspecConsts.C_DeviceAddress);

    internal static InverterCommonData FromBatch(BatchResult batch)
    {
        var data = new InverterCommonData { HasErrors = batch.HasErrors };

        if (batch.TryGet<Types.UInt32>(SunspecConsts.SunSpec_ID, out var id))
            data.SunSpecId = id.Value;
        if (batch.TryGet<String32>(SunspecConsts.C_Manufacturer, out var mfr))
            data.Manufacturer = mfr.Value;
        if (batch.TryGet<String32>(SunspecConsts.C_Model, out var mdl))
            data.Model = mdl.Value;
        if (batch.TryGet<String16>(SunspecConsts.C_Version, out var ver))
            data.Version = ver.Value;
        if (batch.TryGet<String32>(SunspecConsts.C_SerialNumber, out var sn))
            data.SerialNumber = sn.Value;
        if (batch.TryGet<Types.UInt16>(SunspecConsts.C_DeviceAddress, out var addr))
            data.DeviceAddress = addr.Value;

        return data;
    }
}
