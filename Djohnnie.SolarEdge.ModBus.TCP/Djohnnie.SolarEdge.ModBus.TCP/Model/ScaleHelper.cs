using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Internal helpers for applying SunSpec scale factors to raw register values
/// read from a <see cref="BatchResult"/>, and for building definition lists.
/// </summary>
internal static class ScaleHelper
{
    // SunSpec "not implemented" sentinels — values the device writes when a register
    // has no valid data. Treat these as null rather than scaling a garbage number.
    private const short   NotImplementedI16  = unchecked((short)0x8000);   // -32768
    private const ushort  NotImplementedU16  = 0xFFFF;
    private const uint    NotImplementedAcc32 = 0x00000000;

    /// <summary>Int16 raw value × 10^SF → float. Returns null if either register failed or
    /// contains the SunSpec "not implemented" sentinel (0x8000 / 0xFFFF).</summary>
    internal static float? ScaledI16(this BatchResult r, ushort addr, ushort sfAddr)
    {
        if (!r.TryGet<Types.Int16>(addr, out var val)) return null;
        if (val.Value == NotImplementedI16) return null;
        if (!r.TryGet<Types.Int16>(sfAddr, out var sf)) return null;
        if (sf.Value == NotImplementedI16) return null;
        return val.Value * MathF.Pow(10f, sf.Value);
    }

    /// <summary>UInt16 raw value × 10^SF → float. Returns null if either register failed or
    /// contains the SunSpec "not implemented" sentinel (0xFFFF).</summary>
    internal static float? ScaledU16(this BatchResult r, ushort addr, ushort sfAddr)
    {
        if (!r.TryGet<Types.UInt16>(addr, out var val)) return null;
        if (val.Value == NotImplementedU16) return null;
        if (!r.TryGet<Types.Int16>(sfAddr, out var sf)) return null;
        if (sf.Value == NotImplementedI16) return null;
        return val.Value * MathF.Pow(10f, sf.Value);
    }

    /// <summary>
    /// Acc32 (uint) × 10^SF → double. Uses double to preserve precision for large
    /// accumulated energy values (Wh counters). Returns null if either register failed.
    /// Note: Acc32 sentinel 0x00000000 is intentionally not treated as null because
    /// a freshly-reset energy counter legitimately reads zero.
    /// </summary>
    internal static double? ScaledAcc32(this BatchResult r, ushort addr, ushort sfAddr)
    {
        if (!r.TryGet<Acc32>(addr, out var val)) return null;
        if (!r.TryGet<Types.Int16>(sfAddr, out var sf)) return null;
        if (sf.Value == NotImplementedI16) return null;
        return val.Value * Math.Pow(10.0, sf.Value);
    }

    /// <summary>
    /// Returns the <see cref="SunspecDefinition"/>s for the given register addresses,
    /// silently skipping any address not present in <see cref="SunspecConsts.SunspecDefinitions"/>.
    /// </summary>
    internal static IReadOnlyList<SunspecDefinition> DefinitionsFor(params ushort[] addresses)
        => addresses
            .Where(SunspecConsts.SunspecDefinitions.ContainsKey)
            .Select(a => SunspecConsts.SunspecDefinitions[a])
            .ToList();
}
