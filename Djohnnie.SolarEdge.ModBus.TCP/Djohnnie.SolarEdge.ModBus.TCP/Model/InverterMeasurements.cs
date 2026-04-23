using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Real-time AC and DC measurements from the SolarEdge inverter (SunSpec model 1,
/// registers 40071–40117). Scale factors are applied internally; all properties
/// carry engineering-unit values. A property is <c>null</c> when its register (or
/// its scale-factor register) could not be read.
/// </summary>
public sealed class InverterMeasurements
{
    // ── AC Current ─────────────────────────────────────────────────────────────

    /// <summary>Total AC output current (A).</summary>
    public float? AcCurrentA { get; private set; }

    /// <summary>AC phase-A output current (A). Not applicable on single-phase inverters.</summary>
    public float? AcCurrentPhaseA { get; private set; }

    /// <summary>AC phase-B output current (A). Not applicable on single-phase inverters.</summary>
    public float? AcCurrentPhaseB { get; private set; }

    /// <summary>AC phase-C output current (A). Not applicable on single-phase inverters.</summary>
    public float? AcCurrentPhaseC { get; private set; }

    // ── AC Voltage ─────────────────────────────────────────────────────────────

    /// <summary>AC line-to-line voltage A–B (V).</summary>
    public float? AcVoltageAB { get; private set; }

    /// <summary>AC line-to-line voltage B–C (V).</summary>
    public float? AcVoltageBC { get; private set; }

    /// <summary>AC line-to-line voltage C–A (V).</summary>
    public float? AcVoltageCA { get; private set; }

    /// <summary>AC line-to-neutral voltage phase A (V).</summary>
    public float? AcVoltageAN { get; private set; }

    /// <summary>AC line-to-neutral voltage phase B (V).</summary>
    public float? AcVoltageBN { get; private set; }

    /// <summary>AC line-to-neutral voltage phase C (V).</summary>
    public float? AcVoltageCN { get; private set; }

    // ── AC Power & Frequency ───────────────────────────────────────────────────

    /// <summary>AC real (active) power output (W). Negative = consuming from grid.</summary>
    public float? AcPowerW { get; private set; }

    /// <summary>AC grid frequency (Hz).</summary>
    public float? AcFrequencyHz { get; private set; }

    /// <summary>AC apparent power (VA).</summary>
    public float? ApparentPowerVA { get; private set; }

    /// <summary>AC reactive power (VAR).</summary>
    public float? ReactivePowerVAR { get; private set; }

    /// <summary>Power factor (%).</summary>
    public float? PowerFactor { get; private set; }

    // ── Lifetime Energy ────────────────────────────────────────────────────────

    /// <summary>
    /// Lifetime AC energy production (Wh). Returned as <c>double</c> to preserve
    /// precision for large accumulated values.
    /// </summary>
    public double? LifetimeEnergyWh { get; private set; }

    // ── DC Input ───────────────────────────────────────────────────────────────

    /// <summary>DC input current from PV array (A).</summary>
    public float? DcCurrentA { get; private set; }

    /// <summary>DC input voltage from PV array (V).</summary>
    public float? DcVoltageV { get; private set; }

    /// <summary>DC input power from PV array (W).</summary>
    public float? DcPowerW { get; private set; }

    // ── Temperatures ───────────────────────────────────────────────────────────

    /// <summary>Heat-sink temperature (°C).</summary>
    public float? HeatSinkTemperatureC { get; private set; }

    /// <summary>Ambient temperature (°C).</summary>
    public float? AmbientTemperatureC { get; private set; }

    /// <summary>Module temperature (°C).</summary>
    public float? ModuleTemperatureC { get; private set; }

    // ── Status ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// SunSpec operating state:
    /// 1=Off, 2=Sleeping, 3=Starting, 4=MPPT, 5=Throttled, 6=Shutting down,
    /// 7=Fault, 8=Standby.
    /// </summary>
    public ushort? Status { get; private set; }

    /// <summary>Vendor-defined operating state and error codes.</summary>
    public ushort? VendorStatus { get; private set; }

    // ── Errors ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// <c>true</c> if one or more registers could not be read from the device.
    /// Individual properties that could not be populated will be <c>null</c>.
    /// </summary>
    public bool HasErrors { get; private set; }

    private InverterMeasurements() { }

    internal static IReadOnlyList<SunspecDefinition> RequiredRegisters { get; } =
        ScaleHelper.DefinitionsFor(
            SunspecConsts.I_AC_Current,       SunspecConsts.I_AC_CurrentA,
            SunspecConsts.I_AC_CurrentB,      SunspecConsts.I_AC_CurrentC,
            SunspecConsts.I_AC_Current_SF,
            SunspecConsts.I_AC_VoltageAB,     SunspecConsts.I_AC_VoltageBC,
            SunspecConsts.I_AC_VoltageCA,     SunspecConsts.I_AC_VoltageAN,
            SunspecConsts.I_AC_VoltageBN,     SunspecConsts.I_AC_VoltageCN,
            SunspecConsts.I_AC_Voltage_SF,
            SunspecConsts.I_AC_Power,         SunspecConsts.I_AC_Power_SF,
            SunspecConsts.I_AC_Frequency,     SunspecConsts.I_AC_Frequency_SF,
            SunspecConsts.I_AC_VA,            SunspecConsts.I_AC_VA_SF,
            SunspecConsts.I_AC_VAR,           SunspecConsts.I_AC_VAR_SF,
            SunspecConsts.I_AC_PF,            SunspecConsts.I_AC_PF_SF,
            SunspecConsts.I_AC_Energy_WH,     SunspecConsts.I_AC_Energy_WH_SF,
            SunspecConsts.I_DC_Current,       SunspecConsts.I_DC_Current_SF,
            SunspecConsts.I_DC_Voltage,       SunspecConsts.I_DC_Voltage_SF,
            SunspecConsts.I_DC_Power,         SunspecConsts.I_DC_Power_SF,
            SunspecConsts.I_Temp_Sink,        SunspecConsts.I_Temp_Amb,
            SunspecConsts.I_Temp_Module,      SunspecConsts.I_Temp_SF,
            SunspecConsts.I_Status,           SunspecConsts.I_Status_Vendor);

    internal static InverterMeasurements FromBatch(BatchResult batch)
    {
        var data = new InverterMeasurements { HasErrors = batch.HasErrors };

        data.AcCurrentA      = batch.ScaledU16(SunspecConsts.I_AC_Current,    SunspecConsts.I_AC_Current_SF);
        data.AcCurrentPhaseA = batch.ScaledU16(SunspecConsts.I_AC_CurrentA,   SunspecConsts.I_AC_Current_SF);
        data.AcCurrentPhaseB = batch.ScaledU16(SunspecConsts.I_AC_CurrentB,   SunspecConsts.I_AC_Current_SF);
        data.AcCurrentPhaseC = batch.ScaledU16(SunspecConsts.I_AC_CurrentC,   SunspecConsts.I_AC_Current_SF);

        data.AcVoltageAB     = batch.ScaledU16(SunspecConsts.I_AC_VoltageAB,  SunspecConsts.I_AC_Voltage_SF);
        data.AcVoltageBC     = batch.ScaledU16(SunspecConsts.I_AC_VoltageBC,  SunspecConsts.I_AC_Voltage_SF);
        data.AcVoltageCA     = batch.ScaledU16(SunspecConsts.I_AC_VoltageCA,  SunspecConsts.I_AC_Voltage_SF);
        data.AcVoltageAN     = batch.ScaledU16(SunspecConsts.I_AC_VoltageAN,  SunspecConsts.I_AC_Voltage_SF);
        data.AcVoltageBN     = batch.ScaledU16(SunspecConsts.I_AC_VoltageBN,  SunspecConsts.I_AC_Voltage_SF);
        data.AcVoltageCN     = batch.ScaledU16(SunspecConsts.I_AC_VoltageCN,  SunspecConsts.I_AC_Voltage_SF);

        data.AcPowerW        = batch.ScaledI16(SunspecConsts.I_AC_Power,      SunspecConsts.I_AC_Power_SF);
        data.AcFrequencyHz   = batch.ScaledU16(SunspecConsts.I_AC_Frequency,  SunspecConsts.I_AC_Frequency_SF);
        data.ApparentPowerVA = batch.ScaledI16(SunspecConsts.I_AC_VA,         SunspecConsts.I_AC_VA_SF);
        data.ReactivePowerVAR = batch.ScaledI16(SunspecConsts.I_AC_VAR,       SunspecConsts.I_AC_VAR_SF);
        data.PowerFactor     = batch.ScaledI16(SunspecConsts.I_AC_PF,         SunspecConsts.I_AC_PF_SF);

        data.LifetimeEnergyWh = batch.ScaledAcc32(SunspecConsts.I_AC_Energy_WH, SunspecConsts.I_AC_Energy_WH_SF);

        data.DcCurrentA      = batch.ScaledU16(SunspecConsts.I_DC_Current,    SunspecConsts.I_DC_Current_SF);
        data.DcVoltageV      = batch.ScaledU16(SunspecConsts.I_DC_Voltage,    SunspecConsts.I_DC_Voltage_SF);
        data.DcPowerW        = batch.ScaledI16(SunspecConsts.I_DC_Power,      SunspecConsts.I_DC_Power_SF);

        data.HeatSinkTemperatureC = batch.ScaledI16(SunspecConsts.I_Temp_Sink,   SunspecConsts.I_Temp_SF);
        data.AmbientTemperatureC  = batch.ScaledI16(SunspecConsts.I_Temp_Amb,    SunspecConsts.I_Temp_SF);
        data.ModuleTemperatureC   = batch.ScaledI16(SunspecConsts.I_Temp_Module, SunspecConsts.I_Temp_SF);

        if (batch.TryGet<Types.UInt16>(SunspecConsts.I_Status, out var st))
            data.Status = st.Value;
        if (batch.TryGet<Types.UInt16>(SunspecConsts.I_Status_Vendor, out var stv))
            data.VendorStatus = stv.Value;

        return data;
    }
}
