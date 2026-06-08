using System;
using Cobalt.Base.IO;

namespace Cobalt.BitTwiddle;

public struct BitAccessor64
{
	private ulong _value;

	public ulong this[BitField field]
	{
		get
		{
			return (_value >> field.BitPosition) & Utils.MaxValueForBitCount(field.BitLength);
		}
		set
		{
			ulong num = Utils.MaxValueForBitCount(field.BitLength);
			_value = (_value & ~(num << field.BitPosition)) | (value << field.BitPosition);
		}
	}

	public ulong Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public void WriteBits(CobaltBinaryWriter writer, int bits)
	{
		switch (bits)
		{
		case 64:
			writer.Write(_value);
			break;
		case 56:
			writer.Write((uint)_value);
			writer.Write((ushort)(_value >> 32));
			writer.Write((byte)(_value >> 48));
			break;
		case 48:
			writer.Write((uint)_value);
			writer.Write((ushort)(_value >> 32));
			break;
		case 40:
			writer.Write((uint)_value);
			writer.Write((byte)(_value >> 32));
			break;
		case 32:
			writer.Write((uint)_value);
			break;
		case 24:
			writer.Write((ushort)_value);
			writer.Write((byte)(_value >> 16));
			break;
		case 16:
			writer.Write((ushort)_value);
			break;
		case 8:
			writer.Write((byte)_value);
			break;
		default:
			throw new ArgumentException("Bits to write must be ^2");
		}
	}
}
