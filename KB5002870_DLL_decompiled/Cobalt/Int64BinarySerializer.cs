using System;
using System.Runtime.InteropServices;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt;

[BinarySerializer(typeof(long))]
public class Int64BinarySerializer : IBinarySerializer<long>
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int1_8
	{
		public const int BitsForType = 1;

		public const int BitsForSign = 1;

		public const int BitsForInt = 6;

		public const int BitsTotal = 8;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 1;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -64L;

		public const long MaxValue = 63L;

		public static readonly BitField FieldType = new BitField(1, 0);

		public static readonly BitField FieldSign = new BitField(1, 1);

		public static readonly BitField FieldInt = new BitField(6, 2);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int2_16
	{
		public const int BitsForType = 2;

		public const int BitsForSign = 1;

		public const int BitsForInt = 13;

		public const int BitsTotal = 16;

		public const int BitsForAccessor = 16;

		public const int FieldTypeValue = 2;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -8192L;

		public const long MaxValue = 8191L;

		public static readonly BitField FieldType = new BitField(2, 0);

		public static readonly BitField FieldSign = new BitField(1, 2);

		public static readonly BitField FieldInt = new BitField(13, 3);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int3_24
	{
		public const int BitsForType = 3;

		public const int BitsForSign = 1;

		public const int BitsForInt = 20;

		public const int BitsTotal = 24;

		public const int BitsForAccessor = 24;

		public const int FieldTypeValue = 4;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -1048576L;

		public const long MaxValue = 1048575L;

		public static readonly BitField FieldType = new BitField(3, 0);

		public static readonly BitField FieldSign = new BitField(1, 3);

		public static readonly BitField FieldInt = new BitField(20, 4);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int4_32
	{
		public const int BitsForType = 4;

		public const int BitsForSign = 1;

		public const int BitsForInt = 27;

		public const int BitsTotal = 32;

		public const int BitsForAccessor = 32;

		public const int FieldTypeValue = 8;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -134217728L;

		public const long MaxValue = 134217727L;

		public static readonly BitField FieldType = new BitField(4, 0);

		public static readonly BitField FieldSign = new BitField(1, 4);

		public static readonly BitField FieldInt = new BitField(27, 5);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int5_40
	{
		public const int BitsForType = 5;

		public const int BitsForSign = 1;

		public const int BitsForInt = 34;

		public const int BitsTotal = 40;

		public const int BitsForAccessor = 40;

		public const int FieldTypeValue = 16;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -17179869184L;

		public const long MaxValue = 17179869183L;

		public static readonly BitField FieldType = new BitField(5, 0);

		public static readonly BitField FieldSign = new BitField(1, 5);

		public static readonly BitField FieldInt = new BitField(34, 6);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int6_48
	{
		public const int BitsForType = 6;

		public const int BitsForSign = 1;

		public const int BitsForInt = 41;

		public const int BitsTotal = 48;

		public const int BitsForAccessor = 48;

		public const int FieldTypeValue = 32;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -2199023255552L;

		public const long MaxValue = 2199023255551L;

		public static readonly BitField FieldType = new BitField(6, 0);

		public static readonly BitField FieldSign = new BitField(1, 6);

		public static readonly BitField FieldInt = new BitField(41, 7);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int7_56
	{
		public const int BitsForType = 7;

		public const int BitsForSign = 1;

		public const int BitsForInt = 48;

		public const int BitsTotal = 56;

		public const int BitsForAccessor = 56;

		public const int FieldTypeValue = 64;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = -281474976710656L;

		public const long MaxValue = 281474976710655L;

		public static readonly BitField FieldType = new BitField(7, 0);

		public static readonly BitField FieldSign = new BitField(1, 7);

		public static readonly BitField FieldInt = new BitField(48, 8);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct Int8_72
	{
		public const int BitsForSign = 1;

		public const int BitsForType = 8;

		public const int BitsForInt = 63;

		public const int BitsTotal = 72;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 128;

		public const int FieldSignPositiveValue = 0;

		public const int FieldSignNegativeValue = 1;

		public const long MinValue = long.MinValue;

		public const long MaxValue = long.MaxValue;

		public static readonly BitField FieldType = new BitField(8, 0);

		public static readonly BitField FieldSign = new BitField(1, 0);

		public static readonly BitField FieldInt = new BitField(63, 1);
	}

	public static readonly Int64BinarySerializer Singleton = new Int64BinarySerializer();

	void IBinarySerializer<long>.WriteToBinary(CobaltBinaryWriter writer, long value)
	{
		WriteToBinary(writer, value);
	}

	long IBinarySerializer<long>.ReadFromBinary(CobaltBinaryReader reader)
	{
		return ReadFromBinary(reader);
	}

	ulong IBinarySerializer<long>.GetBinarySerializedSize(long value)
	{
		return GetBinarySerializedSize(value);
	}

	public static long ReadFromBinary(CobaltBinaryReader reader)
	{
		BitVector64 bitsAddTo = reader.ReadBits(8);
		if (bitsAddTo.Value == 0)
		{
			return 0L;
		}
		byte b = 1;
		checked
		{
			while ((b & bitsAddTo.Value) == 0)
			{
				b <<= 1;
			}
			long num;
			if (bitsAddTo[Int1_8.FieldType] == 1)
			{
				num = (long)bitsAddTo[Int1_8.FieldInt];
				if (bitsAddTo[Int1_8.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int2_16.FieldType] == 2)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 8);
				num = (long)bitsAddTo[Int2_16.FieldInt];
				if (bitsAddTo[Int2_16.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int3_24.FieldType] == 4)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 16);
				num = (long)bitsAddTo[Int3_24.FieldInt];
				if (bitsAddTo[Int3_24.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int4_32.FieldType] == 8)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 24);
				num = (long)bitsAddTo[Int4_32.FieldInt];
				if (bitsAddTo[Int4_32.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int5_40.FieldType] == 16)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 32);
				num = (long)bitsAddTo[Int5_40.FieldInt];
				if (bitsAddTo[Int5_40.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int6_48.FieldType] == 32)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 40);
				num = (long)bitsAddTo[Int6_48.FieldInt];
				if (bitsAddTo[Int6_48.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else if (bitsAddTo[Int7_56.FieldType] == 64)
			{
				bitsAddTo = reader.ReadMoreBits(bitsAddTo, 48);
				num = (long)bitsAddTo[Int7_56.FieldInt];
				if (bitsAddTo[Int7_56.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			else
			{
				if (bitsAddTo[Int8_72.FieldType] != 128)
				{
					throw new ErrorExceptionTag(23621709u, ErrorValue.InvalidSerialization);
				}
				bitsAddTo = reader.ReadBits(64);
				num = (long)bitsAddTo[Int8_72.FieldInt];
				if (bitsAddTo[Int8_72.FieldSign] != 0)
				{
					num = -num - 1;
				}
			}
			return num;
		}
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, long value)
	{
		if (value == 0)
		{
			writer.Write((byte)0);
			return;
		}
		checked
		{
			if (value >= -64 && value <= 63)
			{
				BitAccessor64 bitAccessor = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor[Int1_8.FieldSign] = 0uL;
					bitAccessor[Int1_8.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor[Int1_8.FieldSign] = 1uL;
					bitAccessor[Int1_8.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor[Int1_8.FieldType] = 1uL;
				bitAccessor.WriteBits(writer, 8);
				return;
			}
			if (value >= -8192 && value <= 8191)
			{
				BitAccessor64 bitAccessor2 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor2[Int2_16.FieldSign] = 0uL;
					bitAccessor2[Int2_16.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor2[Int2_16.FieldSign] = 1uL;
					bitAccessor2[Int2_16.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor2[Int2_16.FieldType] = 2uL;
				bitAccessor2.WriteBits(writer, 16);
				return;
			}
			if (value >= -1048576 && value <= 1048575)
			{
				BitAccessor64 bitAccessor3 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor3[Int3_24.FieldSign] = 0uL;
					bitAccessor3[Int3_24.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor3[Int3_24.FieldSign] = 1uL;
					bitAccessor3[Int3_24.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor3[Int3_24.FieldType] = 4uL;
				bitAccessor3.WriteBits(writer, 24);
				return;
			}
			if (value >= -134217728 && value <= 134217727)
			{
				BitAccessor64 bitAccessor4 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor4[Int4_32.FieldSign] = 0uL;
					bitAccessor4[Int4_32.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor4[Int4_32.FieldSign] = 1uL;
					bitAccessor4[Int4_32.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor4[Int4_32.FieldType] = 8uL;
				bitAccessor4.WriteBits(writer, 32);
				return;
			}
			if (value >= -17179869184L && value <= 17179869183L)
			{
				BitAccessor64 bitAccessor5 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor5[Int5_40.FieldSign] = 0uL;
					bitAccessor5[Int5_40.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor5[Int5_40.FieldSign] = 1uL;
					bitAccessor5[Int5_40.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor5[Int5_40.FieldType] = 16uL;
				bitAccessor5.WriteBits(writer, 40);
				return;
			}
			if (value >= -2199023255552L && value <= 2199023255551L)
			{
				BitAccessor64 bitAccessor6 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor6[Int6_48.FieldSign] = 0uL;
					bitAccessor6[Int6_48.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor6[Int6_48.FieldSign] = 1uL;
					bitAccessor6[Int6_48.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor6[Int6_48.FieldType] = 32uL;
				bitAccessor6.WriteBits(writer, 48);
				return;
			}
			if (value >= -281474976710656L && value <= 281474976710655L)
			{
				BitAccessor64 bitAccessor7 = default(BitAccessor64);
				if (value >= 0)
				{
					bitAccessor7[Int7_56.FieldSign] = 0uL;
					bitAccessor7[Int7_56.FieldInt] = (ulong)value;
				}
				else
				{
					bitAccessor7[Int7_56.FieldSign] = 1uL;
					bitAccessor7[Int7_56.FieldInt] = (ulong)Math.Abs(value + 1);
				}
				bitAccessor7[Int7_56.FieldType] = 64uL;
				bitAccessor7.WriteBits(writer, 56);
				return;
			}
			BitAccessor64 bitAccessor8 = default(BitAccessor64);
			bitAccessor8[Int8_72.FieldType] = 128uL;
			bitAccessor8.WriteBits(writer, 8);
			if (value >= 0)
			{
				bitAccessor8[Int8_72.FieldSign] = 0uL;
				bitAccessor8[Int8_72.FieldInt] = (ulong)value;
			}
			else
			{
				bitAccessor8[Int8_72.FieldSign] = 1uL;
				bitAccessor8[Int8_72.FieldInt] = (ulong)Math.Abs(value + 1);
			}
			bitAccessor8.WriteBits(writer, 64);
		}
	}

	public static ulong GetBinarySerializedSize(long value)
	{
		if (value == 0)
		{
			return 1uL;
		}
		if (value >= -64 && value <= 63)
		{
			return 1uL;
		}
		if (value >= -8192 && value <= 8191)
		{
			return 2uL;
		}
		if (value >= -1048576 && value <= 1048575)
		{
			return 3uL;
		}
		if (value >= -134217728 && value <= 134217727)
		{
			return 4uL;
		}
		if (value >= -17179869184L && value <= 17179869183L)
		{
			return 5uL;
		}
		if (value >= -2199023255552L && value <= 2199023255551L)
		{
			return 6uL;
		}
		if (value >= -281474976710656L && value <= 281474976710655L)
		{
			return 7uL;
		}
		return 9uL;
	}
}
