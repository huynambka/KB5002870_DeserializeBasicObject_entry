using System.Runtime.InteropServices;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(ulong))]
public class UInt64BinarySerializer : IBinarySerializer<ulong>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt1_8
	{
		public const int BitsForType = 1;

		public const int BitsForUInt = 7;

		public const int BitsTotal = 8;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 1;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 127uL;

		public static readonly BitField FieldType = new BitField(1, 0);

		public static readonly BitField FieldUInt = new BitField(7, 1);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt2_16
	{
		public const int BitsForType = 2;

		public const int BitsForUInt = 14;

		public const int BitsTotal = 16;

		public const int BitsForAccessor = 16;

		public const int FieldTypeValue = 2;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 16383uL;

		public static readonly BitField FieldType = new BitField(2, 0);

		public static readonly BitField FieldUInt = new BitField(14, 2);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt3_24
	{
		public const int BitsForType = 3;

		public const int BitsForUInt = 21;

		public const int BitsTotal = 24;

		public const int BitsForAccessor = 24;

		public const int FieldTypeValue = 4;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 2097151uL;

		public static readonly BitField FieldType = new BitField(3, 0);

		public static readonly BitField FieldUInt = new BitField(21, 3);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt4_32
	{
		public const int BitsForType = 4;

		public const int BitsForUInt = 28;

		public const int BitsTotal = 32;

		public const int BitsForAccessor = 32;

		public const int FieldTypeValue = 8;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 268435455uL;

		public static readonly BitField FieldType = new BitField(4, 0);

		public static readonly BitField FieldUInt = new BitField(28, 4);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt5_40
	{
		public const int BitsForType = 5;

		public const int BitsForUInt = 35;

		public const int BitsTotal = 40;

		public const int BitsForAccessor = 40;

		public const int FieldTypeValue = 16;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 34359738367uL;

		public static readonly BitField FieldType = new BitField(5, 0);

		public static readonly BitField FieldUInt = new BitField(35, 5);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt6_48
	{
		public const int BitsForType = 6;

		public const int BitsForUInt = 42;

		public const int BitsTotal = 48;

		public const int BitsForAccessor = 48;

		public const int FieldTypeValue = 32;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 4398046511103uL;

		public static readonly BitField FieldType = new BitField(6, 0);

		public static readonly BitField FieldUInt = new BitField(42, 6);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt7_56
	{
		public const int BitsForType = 7;

		public const int BitsForUInt = 49;

		public const int BitsTotal = 56;

		public const int BitsForAccessor = 56;

		public const int FieldTypeValue = 64;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = 562949953421311uL;

		public static readonly BitField FieldType = new BitField(7, 0);

		public static readonly BitField FieldUInt = new BitField(49, 7);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt8_72
	{
		public const int BitsForType = 8;

		public const int BitsForUInt = 64;

		public const int BitsTotal = 72;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 128;

		public const ulong MinValue = 0uL;

		public const ulong MaxValue = ulong.MaxValue;

		public static readonly BitField FieldType = new BitField(8, 0);
	}

	public static readonly UInt64BinarySerializer Singleton = new UInt64BinarySerializer();

	void IBinarySerializer<ulong>.WriteToBinary(CobaltBinaryWriter writer, ulong value)
	{
		WriteToBinary(writer, value);
	}

	ulong IBinarySerializer<ulong>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<ulong>.GetBinarySerializedSize(ulong value)
	{
		return GetBinarySerializedSize(value);
	}

	public static ulong ReadFromBinary(CobaltBinaryReader reader)
	{
		BitVector64 bitsAddTo = reader.ReadBits(8);
		if (bitsAddTo.Value == 0)
		{
			return 0uL;
		}
		if (bitsAddTo[UInt1_8.FieldType] == 1)
		{
			return bitsAddTo[UInt1_8.FieldUInt];
		}
		if (bitsAddTo[UInt2_16.FieldType] == 2)
		{
			return reader.ReadMoreBits(bitsAddTo, 8)[UInt2_16.FieldUInt];
		}
		if (bitsAddTo[UInt3_24.FieldType] == 4)
		{
			return reader.ReadMoreBits(bitsAddTo, 16)[UInt3_24.FieldUInt];
		}
		if (bitsAddTo[UInt4_32.FieldType] == 8)
		{
			return reader.ReadMoreBits(bitsAddTo, 24)[UInt4_32.FieldUInt];
		}
		if (bitsAddTo[UInt5_40.FieldType] == 16)
		{
			return reader.ReadMoreBits(bitsAddTo, 32)[UInt5_40.FieldUInt];
		}
		if (bitsAddTo[UInt6_48.FieldType] == 32)
		{
			return reader.ReadMoreBits(bitsAddTo, 40)[UInt6_48.FieldUInt];
		}
		if (bitsAddTo[UInt7_56.FieldType] == 64)
		{
			return reader.ReadMoreBits(bitsAddTo, 48)[UInt7_56.FieldUInt];
		}
		if (bitsAddTo[UInt8_72.FieldType] == 128)
		{
			return reader.ReadUInt64();
		}
		throw new ErrorExceptionTag(23621707u, ErrorValue.InvalidSerialization);
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ulong value)
	{
		if (value == 0)
		{
			writer.Write((byte)0);
		}
		else if (value <= 127)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[UInt1_8.FieldType] = 1uL;
			bitAccessor[UInt1_8.FieldUInt] = value;
			bitAccessor.WriteBits(writer, 8);
		}
		else if (value <= 16383)
		{
			BitAccessor64 bitAccessor2 = default(BitAccessor64);
			bitAccessor2[UInt2_16.FieldType] = 2uL;
			bitAccessor2[UInt2_16.FieldUInt] = value;
			bitAccessor2.WriteBits(writer, 16);
		}
		else if (value <= 2097151)
		{
			BitAccessor64 bitAccessor3 = default(BitAccessor64);
			bitAccessor3[UInt3_24.FieldType] = 4uL;
			bitAccessor3[UInt3_24.FieldUInt] = value;
			bitAccessor3.WriteBits(writer, 24);
		}
		else if (value <= 268435455)
		{
			BitAccessor64 bitAccessor4 = default(BitAccessor64);
			bitAccessor4[UInt4_32.FieldType] = 8uL;
			bitAccessor4[UInt4_32.FieldUInt] = value;
			bitAccessor4.WriteBits(writer, 32);
		}
		else if (value <= 34359738367L)
		{
			BitAccessor64 bitAccessor5 = default(BitAccessor64);
			bitAccessor5[UInt5_40.FieldType] = 16uL;
			bitAccessor5[UInt5_40.FieldUInt] = value;
			bitAccessor5.WriteBits(writer, 40);
		}
		else if (value <= 4398046511103L)
		{
			BitAccessor64 bitAccessor6 = default(BitAccessor64);
			bitAccessor6[UInt6_48.FieldType] = 32uL;
			bitAccessor6[UInt6_48.FieldUInt] = value;
			bitAccessor6.WriteBits(writer, 48);
		}
		else if (value <= 562949953421311L)
		{
			BitAccessor64 bitAccessor7 = default(BitAccessor64);
			bitAccessor7[UInt7_56.FieldType] = 64uL;
			bitAccessor7[UInt7_56.FieldUInt] = value;
			bitAccessor7.WriteBits(writer, 56);
		}
		else
		{
			BitAccessor64 bitAccessor8 = default(BitAccessor64);
			bitAccessor8[UInt8_72.FieldType] = 128uL;
			bitAccessor8.WriteBits(writer, 8);
			writer.Write(value);
		}
	}

	public static ulong GetBinarySerializedSize(ulong value)
	{
		if (value == 0)
		{
			return 1uL;
		}
		if (value <= 127)
		{
			return 1uL;
		}
		if (value <= 16383)
		{
			return 2uL;
		}
		if (value <= 2097151)
		{
			return 3uL;
		}
		if (value <= 268435455)
		{
			return 4uL;
		}
		if (value <= 34359738367L)
		{
			return 5uL;
		}
		if (value <= 4398046511103L)
		{
			return 6uL;
		}
		if (value <= 562949953421311L)
		{
			return 7uL;
		}
		return 9uL;
	}
}
