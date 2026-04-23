using Djohnnie.SolarEdge.ModBus.TCP.Constants;
using NModbus.Utility;
using System.Runtime.InteropServices;
using System.Text;

namespace Djohnnie.SolarEdge.ModBus.TCP.Converters;

internal static class NumericConverter
{
    internal static void SetValue(this Types.UInt16 result, Span<ushort> data)
    {
        result.SetValue(data[0]);
    }

    internal static void SetValue(this Types.Int16 result, Span<ushort> data)
    {
        Span<short> shortData = MemoryMarshal.Cast<ushort, short>(data);
        result.SetValue(shortData[0]);
    }

    internal static void SetValue(this Types.Acc32 result, Span<ushort> data)
    {
        // Acc32 accumulator registers arrive in big-endian word order (high word first).
        // NOTE: UInt32 and Float32 registers from SolarEdge arrive in little-endian word order
        // (low word first). Both read and write paths for those types use this reversed order.
        var value = ModbusUtility.GetUInt32(data[0], data[1]);
        result.SetValue(value);
    }

    internal static void SetValue(this Types.UInt32 result, Span<ushort> data)
    {
        var value = ModbusUtility.GetUInt32(data[1], data[0]);
        result.SetValue(value);
    }

    internal static void SetValue(this Types.Int32 result, Span<ushort> data)
    {
        Span<int> intData = MemoryMarshal.Cast<ushort, int>(data);
        result.SetValue(intData[0]);
    }

    internal static void SetValue(this Types.UInt64 result, Span<ushort> data)
    {
        Span<ulong> ulongData = MemoryMarshal.Cast<ushort, ulong>(data);
        result.SetValue(ulongData[0]);
    }

    internal static void SetValue(this Types.Float32 result, Span<ushort> data)
    {
        var value = ModbusUtility.GetSingle(data[1], data[0]);
        result.SetValue(value);
    }

    // -------------------------------------------------------------------------
    // Batch-read factory: creates and populates a typed ModbusType from a slice
    // of a raw register buffer without an extra round-trip.
    // -------------------------------------------------------------------------

    /// <summary>
    /// Creates a <see cref="Types.ModbusType"/> instance for <paramref name="def"/>
    /// by parsing <paramref name="raw"/>[<paramref name="offset"/> .. offset+Size].
    /// </summary>
    internal static Types.ModbusType ParseFromSlice(SunspecDefinition def, ushort[] raw, int offset)
    {
        var slice = new Span<ushort>(raw, offset, def.Size);

        if (def.Type == typeof(Types.UInt16))
        {
            var r = MakeBase<Types.UInt16>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.Int16))
        {
            var r = MakeBase<Types.Int16>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.UInt32))
        {
            var r = MakeBase<Types.UInt32>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.Acc32))
        {
            var r = MakeBase<Types.Acc32>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.Int32))
        {
            var r = MakeBase<Types.Int32>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.Float32))
        {
            var r = MakeBase<Types.Float32>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.UInt64))
        {
            var r = MakeBase<Types.UInt64>(def);
            r.SetValue(slice);
            return r;
        }
        if (def.Type == typeof(Types.String16))
        {
            var r = MakeBase<Types.String16>(def);
            r.SetValue(DecodeString(slice));
            return r;
        }
        if (def.Type == typeof(Types.String32))
        {
            var r = MakeBase<Types.String32>(def);
            r.SetValue(DecodeString(slice));
            return r;
        }

        throw new NotSupportedException($"Unsupported MODBUS type '{def.Type}' for address 0x{def.Address:X4}.");
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private static T MakeBase<T>(SunspecDefinition def) where T : Types.ModbusType, new() =>
        new T { Address = def.Address, Name = def.Name, Description = def.Description };

    /// <summary>
    /// Decodes a SunSpec ASCII string from raw register words.
    /// Each register holds two ASCII characters: high byte = first, low byte = second.
    /// Trailing null characters are stripped.
    /// </summary>
    private static string DecodeString(Span<ushort> data)
    {
        var bytes = new byte[data.Length * 2];
        for (int i = 0; i < data.Length; i++)
        {
            bytes[i * 2]     = (byte)(data[i] >> 8);
            bytes[i * 2 + 1] = (byte)(data[i] & 0xFF);
        }
        // Trim null padding, then decode as ASCII
        int len = Array.IndexOf(bytes, (byte)0);
        return Encoding.ASCII.GetString(bytes, 0, len < 0 ? bytes.Length : len);
    }
}
