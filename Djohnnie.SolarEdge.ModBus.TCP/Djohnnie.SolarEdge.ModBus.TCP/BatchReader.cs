using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using Djohnnie.SolarEdge.ModBus.TCP.Converters;
using Djohnnie.SolarEdge.ModBus.TCP.Model;
using Djohnnie.SolarEdge.ModBus.TCP.Types;

namespace Djohnnie.SolarEdge.ModBus.TCP;

/// <summary>
/// Reads multiple MODBUS registers from a SolarEdge inverter in as few TCP round-trips
/// as possible by grouping contiguous (or nearly contiguous) address ranges into batches.
/// </summary>
public interface IBatchReader
{
    /// <summary>
    /// Reads all registers described by <paramref name="definitions"/> in optimised batches.
    /// Always returns a <see cref="BatchResult"/>; failed runs / failed parses are recorded
    /// in <see cref="BatchResult.Errors"/> rather than throwing.
    /// </summary>
    Task<BatchResult> ReadBatchAsync(
        IEnumerable<SunspecDefinition> definitions,
        CancellationToken cancellationToken = default);
}

/// <inheritdoc cref="IBatchReader"/>
public sealed class BatchReader : IBatchReader
{
    /// <summary>
    /// Maximum gap (in spare registers) between two adjacent definitions that will still
    /// be merged into a single read request. Larger gaps trigger a new request.
    /// </summary>
    private const int MaxGap = 8;

    /// <summary>MODBUS FC03 limit: maximum registers per Read Holding Registers call.</summary>
    private const int MaxRegistersPerRequest = 125;

    private readonly IModbusClient _client;

    public BatchReader(IModbusClient client) => _client = client;

    /// <inheritdoc/>
    public async Task<BatchResult> ReadBatchAsync(
        IEnumerable<SunspecDefinition> definitions,
        CancellationToken cancellationToken = default)
    {
        var values = new Dictionary<ushort, ModbusType>();
        var errors = new Dictionary<ushort, Exception>();

        var runs = BuildRuns(definitions);

        foreach (var run in runs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ushort[]? raw = null;
            Exception? runException = null;

            try
            {
                raw = await _client.ReadRawRegistersAsync(
                    run.StartAddress,
                    (ushort)run.Length,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                runException = ex;
            }

            foreach (var def in run.Definitions)
            {
                if (runException != null)
                {
                    errors[def.Address] = runException;
                    continue;
                }

                try
                {
                    int offset = def.Address - run.StartAddress;
                    values[def.Address] = NumericConverter.ParseFromSlice(def, raw!, offset);
                }
                catch (Exception ex)
                {
                    errors[def.Address] = ex;
                }
            }
        }

        return new BatchResult(values, errors);
    }

    // -------------------------------------------------------------------------
    // Run-building logic
    // -------------------------------------------------------------------------

    private static List<Run> BuildRuns(IEnumerable<SunspecDefinition> definitions)
    {
        // Sort ascending by address; skip any definitions without a positive Size.
        var sorted = definitions
            .Where(d => d.Size > 0)
            .OrderBy(d => d.Address)
            .ToList();

        var runs = new List<Run>();
        if (sorted.Count == 0)
            return runs;

        var current = new Run(sorted[0]);

        for (int i = 1; i < sorted.Count; i++)
        {
            var def = sorted[i];

            // Address where the current run ends (exclusive).
            ushort currentEnd = (ushort)(current.StartAddress + current.Length);

            int gap = def.Address - currentEnd;
            int newLength = (def.Address + def.Size) - current.StartAddress;

            if (gap <= MaxGap && newLength <= MaxRegistersPerRequest)
            {
                // Extend the current run.
                current.Extend(def);
            }
            else
            {
                runs.Add(current);
                current = new Run(def);
            }
        }

        runs.Add(current);
        return runs;
    }

    // -------------------------------------------------------------------------
    // Private helper: represents one contiguous read block
    // -------------------------------------------------------------------------

    private sealed class Run
    {
        public ushort StartAddress { get; }
        public int Length { get; private set; }
        public List<SunspecDefinition> Definitions { get; } = new();

        public Run(SunspecDefinition first)
        {
            StartAddress = first.Address;
            Length = first.Size;
            Definitions.Add(first);
        }

        public void Extend(SunspecDefinition def)
        {
            // New length = span from our start to the end of this definition.
            Length = (def.Address + def.Size) - StartAddress;
            Definitions.Add(def);
        }
    }
}
