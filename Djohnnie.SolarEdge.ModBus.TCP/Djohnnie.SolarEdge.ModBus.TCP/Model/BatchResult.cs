using Djohnnie.SolarEdge.ModBus.TCP.Types;
using System.Diagnostics.CodeAnalysis;

namespace Djohnnie.SolarEdge.ModBus.TCP.Model;

/// <summary>
/// Holds the results of a batch MODBUS read.
/// Successful reads are in <see cref="Values"/>; failed reads are in <see cref="Errors"/>.
/// A batch read with one failed run still returns partial results for the other runs.
/// </summary>
public sealed class BatchResult
{
    private readonly IReadOnlyDictionary<ushort, ModbusType> _values;
    private readonly IReadOnlyDictionary<ushort, Exception> _errors;

    /// <summary>Successfully read register values, keyed by MODBUS address.</summary>
    public IReadOnlyDictionary<ushort, ModbusType> Values => _values;

    /// <summary>Exceptions for registers that could not be read, keyed by MODBUS address.</summary>
    public IReadOnlyDictionary<ushort, Exception> Errors => _errors;

    /// <summary>Number of successfully read registers.</summary>
    public int SuccessCount => _values.Count;

    /// <summary>Number of registers that failed to read.</summary>
    public int ErrorCount => _errors.Count;

    /// <summary><c>true</c> if at least one register failed.</summary>
    public bool HasErrors => _errors.Count > 0;

    internal BatchResult(
        Dictionary<ushort, ModbusType> values,
        Dictionary<ushort, Exception> errors)
    {
        _values = values;
        _errors = errors;
    }

    /// <summary>
    /// Returns the value for <paramref name="address"/> cast to <typeparamref name="T"/>.
    /// Throws <see cref="KeyNotFoundException"/> if the address was not read or failed.
    /// </summary>
    public T Get<T>(ushort address) where T : ModbusType
    {
        if (_values.TryGetValue(address, out var value) && value is T typed)
            return typed;

        if (_errors.TryGetValue(address, out var ex))
            throw new InvalidOperationException($"Read failed for address 0x{address:X4}.", ex);

        throw new KeyNotFoundException($"Address 0x{address:X4} was not included in the batch.");
    }

    /// <summary>
    /// Attempts to retrieve the value for <paramref name="address"/> as <typeparamref name="T"/>.
    /// Returns <c>false</c> if the address was not read, failed, or has a different type.
    /// </summary>
    public bool TryGet<T>(ushort address, [NotNullWhen(true)] out T? value) where T : ModbusType
    {
        if (_values.TryGetValue(address, out var raw) && raw is T typed)
        {
            value = typed;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Returns the exception recorded for <paramref name="address"/>, or <c>null</c> if there was none.
    /// </summary>
    public Exception? GetError(ushort address) =>
        _errors.TryGetValue(address, out var ex) ? ex : null;
}
