using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Static data and real-time measurements for one SolarEdge StorEdge battery.
/// Registers use <see cref="Float32"/> directly — no scale factors.
/// </summary>
public sealed class BatteryData
{
    // ── Static / nameplate ─────────────────────────────────────────────────────

    /// <summary>Battery manufacturer name.</summary>
    public string? ManufacturerName { get; private set; }

    /// <summary>Battery model name.</summary>
    public string? Model { get; private set; }

    /// <summary>Battery firmware version string.</summary>
    public string? FirmwareVersion { get; private set; }

    /// <summary>Battery serial number.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Battery MODBUS device ID.</summary>
    public ushort? DeviceId { get; private set; }

    /// <summary>Nameplate rated energy capacity (Wh).</summary>
    public float? RatedEnergyWh { get; private set; }

    /// <summary>Maximum continuous charge power (W).</summary>
    public float? MaxChargeContinuousPowerW { get; private set; }

    /// <summary>Maximum continuous discharge power (W).</summary>
    public float? MaxDischargeContinuousPowerW { get; private set; }

    /// <summary>Maximum peak charge power (W).</summary>
    public float? MaxChargePeakPowerW { get; private set; }

    /// <summary>Maximum peak discharge power (W).</summary>
    public float? MaxDischargePeakPowerW { get; private set; }

    // ── Real-time measurements ─────────────────────────────────────────────────

    /// <summary>Average cell temperature (°C).</summary>
    public float? AverageTemperatureC { get; private set; }

    /// <summary>Maximum cell temperature (°C).</summary>
    public float? MaxTemperatureC { get; private set; }

    /// <summary>Instantaneous terminal voltage (V).</summary>
    public float? InstantaneousVoltageV { get; private set; }

    /// <summary>Instantaneous current (A). Positive = charging, negative = discharging.</summary>
    public float? InstantaneousCurrentA { get; private set; }

    /// <summary>Instantaneous power (W). Positive = charging, negative = discharging.</summary>
    public float? InstantaneousPowerW { get; private set; }

    // ── Lifetime energy counters ───────────────────────────────────────────────

    /// <summary>Lifetime energy exported (discharged) from the battery (Wh).</summary>
    public ulong? LifetimeExportEnergyWh { get; private set; }

    /// <summary>Lifetime energy imported (charged) into the battery (Wh).</summary>
    public ulong? LifetimeImportEnergyWh { get; private set; }

    // ── Capacity & state ───────────────────────────────────────────────────────

    /// <summary>Current usable maximum energy (Wh), may differ from rated due to aging.</summary>
    public float? MaxEnergyWh { get; private set; }

    /// <summary>Currently available energy (Wh).</summary>
    public float? AvailableEnergyWh { get; private set; }

    /// <summary>State of health (%). 100 % = new.</summary>
    public float? StateOfHealthPct { get; private set; }

    /// <summary>State of energy / charge level (%). 100 % = full.</summary>
    public float? StateOfEnergyPct { get; private set; }

    // ── Status ─────────────────────────────────────────────────────────────────

    /// <summary>Battery status bitmask (SolarEdge-defined).</summary>
    public uint? Status { get; private set; }

    /// <summary>Battery internal status bitmask (vendor-defined).</summary>
    public uint? StatusInternal { get; private set; }

    // ── Errors ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// <c>true</c> if one or more registers could not be read from the device.
    /// Individual properties that could not be populated will be <c>null</c>.
    /// </summary>
    public bool HasErrors { get; private set; }

    private BatteryData() { }

    /// <summary>
    /// Battery 1 register addresses in declaration order. For battery index N,
    /// add <c>(N-1) * 0x100</c> to each address to get battery N's equivalent register.
    /// </summary>
    private static readonly ushort[] _battery1Addresses =
    [
        SunspecConsts.Battery_1_Manufacturer_Name,
        SunspecConsts.Battery_1_Model,
        SunspecConsts.Battery_1_Firmware_Version,
        SunspecConsts.Battery_1_Serial_Number,
        SunspecConsts.Battery_1_Device_ID,
        SunspecConsts.Battery_1_Rated_Energy,
        SunspecConsts.Battery_1_Max_Charge_Continues_Power,
        SunspecConsts.Battery_1_Max_Discharge_Continues_Power,
        SunspecConsts.Battery_1_Max_Charge_Peak_Power,
        SunspecConsts.Battery_1_Max_Discharge_Peak_Power,
        SunspecConsts.Battery_1_Average_Temperature,
        SunspecConsts.Battery_1_Max_Temperature,
        SunspecConsts.Battery_1_Instantaneous_Voltage,
        SunspecConsts.Battery_1_Instantaneous_Current,
        SunspecConsts.Battery_1_Instantaneous_Power,
        SunspecConsts.Battery_1_Lifetime_Export_Energy_Counter,
        SunspecConsts.Battery_1_Lifetime_Import_Energy_Counter,
        SunspecConsts.Battery_1_Max_Energy,
        SunspecConsts.Battery_1_Available_Energy,
        SunspecConsts.Battery_1_State_of_Health,
        SunspecConsts.Battery_1_State_of_Energy,
        SunspecConsts.Battery_1_Status,
        SunspecConsts.Battery_1_Status_Internal,
    ];

    internal static IReadOnlyList<SunspecDefinition> RequiredRegisters(int batteryIndex)
    {
        int offset = (batteryIndex - 1) * 0x100;
        return ScaleHelper.DefinitionsFor(
            _battery1Addresses.Select(a => (ushort)(a + offset)).ToArray());
    }

    internal static BatteryData FromBatch(BatchResult batch, int batteryIndex)
    {
        int offset = (batteryIndex - 1) * 0x100;
        ushort Addr(ushort battery1Addr) => (ushort)(battery1Addr + offset);

        var data = new BatteryData { HasErrors = batch.HasErrors };

        if (batch.TryGet<String32>(Addr(SunspecConsts.Battery_1_Manufacturer_Name), out var mfr))
            data.ManufacturerName = mfr.Value;
        if (batch.TryGet<String32>(Addr(SunspecConsts.Battery_1_Model), out var mdl))
            data.Model = mdl.Value;
        if (batch.TryGet<String32>(Addr(SunspecConsts.Battery_1_Firmware_Version), out var fw))
            data.FirmwareVersion = fw.Value;
        if (batch.TryGet<String32>(Addr(SunspecConsts.Battery_1_Serial_Number), out var sn))
            data.SerialNumber = sn.Value;
        if (batch.TryGet<Types.UInt16>(Addr(SunspecConsts.Battery_1_Device_ID), out var devId))
            data.DeviceId = devId.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Rated_Energy), out var re))
            data.RatedEnergyWh = re.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Charge_Continues_Power), out var mcc))
            data.MaxChargeContinuousPowerW = mcc.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Discharge_Continues_Power), out var mdc))
            data.MaxDischargeContinuousPowerW = mdc.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Charge_Peak_Power), out var mcp))
            data.MaxChargePeakPowerW = mcp.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Discharge_Peak_Power), out var mdp))
            data.MaxDischargePeakPowerW = mdp.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Average_Temperature), out var avgT))
            data.AverageTemperatureC = avgT.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Temperature), out var maxT))
            data.MaxTemperatureC = maxT.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Instantaneous_Voltage), out var iv))
            data.InstantaneousVoltageV = iv.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Instantaneous_Current), out var ic))
            data.InstantaneousCurrentA = ic.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Instantaneous_Power), out var ip))
            data.InstantaneousPowerW = ip.Value;
        if (batch.TryGet<Types.UInt64>(Addr(SunspecConsts.Battery_1_Lifetime_Export_Energy_Counter), out var ex))
            data.LifetimeExportEnergyWh = ex.Value;
        if (batch.TryGet<Types.UInt64>(Addr(SunspecConsts.Battery_1_Lifetime_Import_Energy_Counter), out var im))
            data.LifetimeImportEnergyWh = im.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Max_Energy), out var me))
            data.MaxEnergyWh = me.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_Available_Energy), out var ae))
            data.AvailableEnergyWh = ae.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_State_of_Health), out var soh))
            data.StateOfHealthPct = soh.Value;
        if (batch.TryGet<Float32>(Addr(SunspecConsts.Battery_1_State_of_Energy), out var soe))
            data.StateOfEnergyPct = soe.Value;
        if (batch.TryGet<Types.UInt32>(Addr(SunspecConsts.Battery_1_Status), out var st))
            data.Status = st.Value;
        if (batch.TryGet<Types.UInt32>(Addr(SunspecConsts.Battery_1_Status_Internal), out var sti))
            data.StatusInternal = sti.Value;

        return data;
    }
}
