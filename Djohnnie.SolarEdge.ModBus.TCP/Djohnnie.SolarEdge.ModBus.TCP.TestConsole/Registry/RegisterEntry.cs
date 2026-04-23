namespace Djohnnie.SolarEdge.ModBus.TCP.TestConsole.Registry;

/// <summary>
/// How the register value is serialised on the wire when writing.
/// </summary>
public enum WriteType { UShort, Short, UInt, Float }

/// <summary>
/// Describes a single MODBUS holding register that the console app can read (and optionally write).
/// Metadata (name, description, units, data type) is resolved lazily from SunspecConsts.SunspecDefinitions.
/// </summary>
public sealed class RegisterEntry
{
    public ushort Address { get; }
    public bool Writable { get; }
    public WriteType WriteAs { get; }

    /// <summary>
    /// When non-null, the write prompt shows an enum selection instead of a raw numeric input.
    /// </summary>
    public Type? EnumType { get; }

    public RegisterEntry(ushort address, bool writable = false, WriteType writeAs = WriteType.UShort, Type? enumType = null)
    {
        Address = address;
        Writable = writable;
        WriteAs = writeAs;
        EnumType = enumType;
    }
}
