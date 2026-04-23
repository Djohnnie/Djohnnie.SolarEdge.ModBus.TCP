using Djohnnie.SolarEdge.ModBus.TCP.Constants;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Measurements from the SolarEdge revenue-grade meter (Meter 1, SunSpec model 203).
/// Scale factors are applied internally.
/// </summary>
public sealed class MeterData
{
    /// <summary>Total real (active) power measured by the meter (W). Negative = export to grid.</summary>
    public float? AcPowerW { get; private set; }

    /// <summary>
    /// <c>true</c> if one or more registers could not be read from the device.
    /// Individual properties that could not be populated will be <c>null</c>.
    /// </summary>
    public bool HasErrors { get; private set; }

    private MeterData() { }

    internal static IReadOnlyList<SunspecDefinition> RequiredRegisters { get; } =
        ScaleHelper.DefinitionsFor(
            SunspecConsts.M1_AC_Power,
            SunspecConsts.M1_AC_Power_SF);

    internal static MeterData FromBatch(BatchResult batch)
    {
        var data = new MeterData { HasErrors = batch.HasErrors };
        data.AcPowerW = batch.ScaledI16(SunspecConsts.M1_AC_Power, SunspecConsts.M1_AC_Power_SF);
        return data;
    }
}
