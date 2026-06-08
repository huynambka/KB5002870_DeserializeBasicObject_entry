using System.Runtime.InteropServices;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt;

internal static class ExtendedGuidBinaryLayout
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid1_16
	{
		public const int BitsForType = 1;

		public const int BitsForInteger = 10;

		public const int BitsForGuidIndex = 5;

		public const int BitsTotal = 16;

		public const int BitsForAccessor = 16;

		public const bool SupportsLocal = true;

		public const bool SupportsGlobal = false;

		public const ulong MaxIntegerValue = 1023uL;

		public const ulong MaxGuidIndexValue = 31uL;

		public const int FieldTypeValue = 1;

		private static readonly BitField FieldType = new BitField(1, 0);

		private static readonly BitField FieldInteger = new BitField(10, 1);

		private static readonly BitField FieldGuidIndex = new BitField(5, 11);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out uint guidIndex, out bool isLocal)
		{
			bits = reader.ReadMoreBits(bits, 8);
			checked
			{
				integer = (uint)bits[FieldInteger];
				isLocal = true;
				guidIndex = (uint)bits[FieldGuidIndex];
			}
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, uint guidIndex, bool isLocal)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 1uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor[FieldGuidIndex] = guidIndex;
			bitAccessor.WriteBits(writer, 16);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid2_32
	{
		public const int BitsForType = 2;

		public const int BitsForInteger = 26;

		public const int BitsForGuidIndex = 4;

		public const int BitsTotal = 32;

		public const int BitsForAccessor = 32;

		public const bool SupportsLocal = false;

		public const bool SupportsGlobal = true;

		public const ulong MaxIntegerValue = 67108863uL;

		public const ulong MaxGuidIndexValue = 15uL;

		public const int FieldTypeValue = 2;

		private static readonly BitField FieldType = new BitField(2, 0);

		private static readonly BitField FieldInteger = new BitField(26, 2);

		private static readonly BitField FieldGuidIndex = new BitField(4, 28);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out uint guidIndex, out bool isLocal)
		{
			bits = reader.ReadMoreBits(bits, 24);
			checked
			{
				integer = (uint)bits[FieldInteger];
				isLocal = false;
				guidIndex = (uint)bits[FieldGuidIndex];
			}
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, uint guidIndex, bool isLocal)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 2uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor[FieldGuidIndex] = guidIndex;
			bitAccessor.WriteBits(writer, 32);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid3_136
	{
		public const int BitsForType = 3;

		public const int BitsForInteger = 5;

		public const int BitsForGuid = 128;

		public const int BitsTotal = 136;

		public const int BitsForAccessor = 8;

		public const ulong MaxIntegerValue = 31uL;

		public const int FieldTypeValue = 4;

		private static readonly BitField FieldType = new BitField(3, 0);

		private static readonly BitField FieldInteger = new BitField(5, 3);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out ArrayGuid hashedGuid)
		{
			bits = reader.ReadMoreBits(bits, 0);
			integer = checked((uint)bits[FieldInteger]);
			hashedGuid = new ArrayGuid(reader.ReadBytes(16));
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, ArrayGuid guid)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 4uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor.WriteBits(writer, 8);
			writer.Write(guid);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid4_48
	{
		public const int BitsForType = 4;

		public const int BitsForInteger = 32;

		public const int BitsForLocalFlag = 1;

		public const int BitsForGuidIndex = 11;

		public const int BitsTotal = 48;

		public const int BitsForAccessor = 48;

		public const bool SupportsLocal = true;

		public const bool SupportsGlobal = true;

		public const ulong MaxIntegerValue = 4294967295uL;

		public const ulong MaxGuidIndexValue = 2047uL;

		public const int FieldTypeValue = 8;

		private static readonly BitField FieldType = new BitField(4, 0);

		private static readonly BitField FieldInteger = new BitField(32, 4);

		private static readonly BitField FieldLocalFlag = new BitField(1, 36);

		private static readonly BitField FieldGuidIndex = new BitField(11, 37);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out uint guidIndex, out bool isLocal)
		{
			bits = reader.ReadMoreBits(bits, 40);
			checked
			{
				integer = (uint)bits[FieldInteger];
				isLocal = bits[FieldLocalFlag] == 1;
				guidIndex = (uint)bits[FieldGuidIndex];
			}
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, uint guidIndex, bool isLocal)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 8uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor[FieldLocalFlag] = (ulong)(isLocal ? 1 : 0);
			bitAccessor[FieldGuidIndex] = guidIndex;
			bitAccessor.WriteBits(writer, 48);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid6_144
	{
		public const int BitsForType = 6;

		public const int BitsForInteger = 10;

		public const int BitsForGuid = 128;

		public const int BitsTotal = 144;

		public const int BitsForAccessor = 16;

		public const ulong MaxIntegerValue = 1023uL;

		public const int FieldTypeValue = 32;

		private static readonly BitField FieldType = new BitField(6, 0);

		private static readonly BitField FieldInteger = new BitField(10, 6);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out ArrayGuid hashedGuid)
		{
			bits = reader.ReadMoreBits(bits, 8);
			integer = checked((uint)bits[FieldInteger]);
			hashedGuid = new ArrayGuid(reader.ReadBytes(16));
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, ArrayGuid guid)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 32uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor.WriteBits(writer, 16);
			writer.Write(guid);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid7_152
	{
		public const int BitsForType = 7;

		public const int BitsForInteger = 17;

		public const int BitsForGuid = 128;

		public const int BitsTotal = 152;

		public const int BitsForAccessor = 24;

		public const ulong MaxIntegerValue = 131071uL;

		public const int FieldTypeValue = 64;

		private static readonly BitField FieldType = new BitField(7, 0);

		private static readonly BitField FieldInteger = new BitField(17, 7);

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out ArrayGuid hashedGuid)
		{
			bits = reader.ReadMoreBits(bits, 16);
			integer = checked((uint)bits[FieldInteger]);
			hashedGuid = new ArrayGuid(reader.ReadBytes(16));
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, ArrayGuid guid)
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[FieldType] = 64uL;
			bitAccessor[FieldInteger] = integer;
			bitAccessor.WriteBits(writer, 24);
			writer.Write(guid);
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ExtendedGuid8_168
	{
		public const int BitsForType = 8;

		public const int BitsForInteger = 32;

		public const int BitsForGuid = 128;

		public const int BitsTotal = 168;

		public const ulong MaxIntegerValue = 4294967295uL;

		public const int FieldTypeValue = 128;

		public static void Read(BitVector64 bits, CobaltBinaryReader reader, out uint integer, out ArrayGuid hashedGuid)
		{
			hashedGuid = new ArrayGuid(reader.ReadBytes(16));
			integer = reader.ReadUInt32();
		}

		public static void Write(CobaltBinaryWriter writer, uint integer, ArrayGuid guid)
		{
			writer.Write((byte)128);
			writer.Write(guid);
			writer.Write(integer);
		}
	}
}
