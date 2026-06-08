using System.Runtime.InteropServices;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt;

internal static class SerialNumberBinaryLayout
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SerialNumber1_32
	{
		public const int BitsForType = 1;

		public const int BitsForLocalFlag = 1;

		public const int BitsForGuidIndex = 4;

		public const int BitsForSequential = 26;

		public const int BitsTotal = 32;

		public const int BitsForAccessor = 32;

		public const int FieldTypeValue = 1;

		private static readonly BitField FieldType = new BitField(1, 0);

		private static readonly BitField FieldLocalFlag = new BitField(1, 1);

		private static readonly BitField FieldGuidIndex = new BitField(4, 2);

		private static readonly BitField FieldSequential = new BitField(26, 6);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out ulong sequential, out uint guidIndex, out bool isLocal)
		{
			bits = reader.ReadMoreBits(bits, 24);
			sequential = bits[FieldSequential];
			guidIndex = checked((uint)bits[FieldGuidIndex]);
			isLocal = bits[FieldLocalFlag] == 1;
		}

		public static void Write(CobaltBinaryWriter writer, ulong sequential, uint guidIndex, bool isLocal)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 1uL;
			bitAccessor[FieldSequential] = sequential;
			bitAccessor[FieldLocalFlag] = (ulong)(isLocal ? 1 : 0);
			bitAccessor[FieldGuidIndex] = guidIndex;
			bitAccessor.WriteBits(writer, 32);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SerialNumber2_48
	{
		public const int BitsForType = 2;

		public const int BitsForLocalFlag = 1;

		public const int BitsForGuidIndex = 10;

		public const int BitsForSequential = 35;

		public const int BitsTotal = 48;

		public const int BitsForAccessor = 48;

		public const int FieldTypeValue = 2;

		private static readonly BitField FieldType = new BitField(2, 0);

		private static readonly BitField FieldLocalFlag = new BitField(1, 2);

		private static readonly BitField FieldGuidIndex = new BitField(10, 3);

		private static readonly BitField FieldSequential = new BitField(35, 13);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out ulong sequential, out uint guidIndex, out bool isLocal)
		{
			bits = reader.ReadMoreBits(bits, 40);
			sequential = bits[FieldSequential];
			guidIndex = checked((uint)bits[FieldGuidIndex]);
			isLocal = bits[FieldLocalFlag] == 1;
		}

		public static void Write(CobaltBinaryWriter writer, ulong sequential, uint guidIndex, bool isLocal)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 2uL;
			bitAccessor[FieldSequential] = sequential;
			bitAccessor[FieldLocalFlag] = (ulong)(isLocal ? 1 : 0);
			bitAccessor[FieldGuidIndex] = guidIndex;
			bitAccessor.WriteBits(writer, 48);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct SerialNumber8_200
	{
		public const int BitsForType = 8;

		public const int BitsForGuid = 128;

		public const int BitsForSequential = 64;

		public const int BitsTotal = 200;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 128;

		private static readonly BitField FieldType = new BitField(8, 0);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out ulong sequential, out ArrayGuid hashedGuid)
		{
			hashedGuid = new ArrayGuid(reader.ReadBytes(16));
			sequential = reader.ReadUInt64();
		}

		public static void Write(CobaltBinaryWriter writer, ulong sequential, ArrayGuid guid)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 128uL;
			bitAccessor.WriteBits(writer, 8);
			writer.Write(guid);
			writer.Write(sequential);
		}
	}
}
