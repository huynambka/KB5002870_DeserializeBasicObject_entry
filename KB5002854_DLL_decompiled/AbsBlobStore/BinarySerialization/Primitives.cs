using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using AbsBlobStore.BitTwiddle;

namespace AbsBlobStore.BinarySerialization;

public static class Primitives
{
	public struct PrimitiveInfo
	{
		public Type NativeType;

		public MethodInfo ItemReadMethod;

		public MethodInfo ItemWriteMethod;

		public MethodInfo ItemSizeMethod;
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt1_8
	{
		public const int BitsForType = 1;

		public const int BitsForUInt = 7;

		public const int BitsTotal = 8;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 1;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(1, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(7, 1);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt2_16
	{
		public const int BitsForType = 2;

		public const int BitsForUInt = 14;

		public const int BitsTotal = 16;

		public const int BitsForAccessor = 16;

		public const int FieldTypeValue = 2;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(2, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(14, 2);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt3_24
	{
		public const int BitsForType = 3;

		public const int BitsForUInt = 21;

		public const int BitsTotal = 24;

		public const int BitsForAccessor = 24;

		public const int FieldTypeValue = 4;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(3, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(21, 3);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt4_32
	{
		public const int BitsForType = 4;

		public const int BitsForUInt = 28;

		public const int BitsTotal = 32;

		public const int BitsForAccessor = 32;

		public const int FieldTypeValue = 8;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(4, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(28, 4);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt5_40
	{
		public const int BitsForType = 5;

		public const int BitsForUInt = 35;

		public const int BitsTotal = 40;

		public const int BitsForAccessor = 40;

		public const int FieldTypeValue = 16;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(5, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(35, 5);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt6_48
	{
		public const int BitsForType = 6;

		public const int BitsForUInt = 42;

		public const int BitsTotal = 48;

		public const int BitsForAccessor = 48;

		public const int FieldTypeValue = 32;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(6, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(42, 6);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt7_56
	{
		public const int BitsForType = 7;

		public const int BitsForUInt = 49;

		public const int BitsTotal = 56;

		public const int BitsForAccessor = 56;

		public const int FieldTypeValue = 64;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(7, 0);

		public static readonly BitAccessor64.Field FieldUInt = new BitAccessor64.Field(49, 7);
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct UInt8_72
	{
		public const int BitsForType = 8;

		public const int BitsForUInt = 64;

		public const int BitsTotal = 72;

		public const int BitsForAccessor = 8;

		public const int FieldTypeValue = 128;

		public static readonly BitAccessor64.Field FieldType = new BitAccessor64.Field(8, 0);
	}

	public delegate T ReadItem<T>(AbsBinaryReader reader);

	public delegate void WriteItem<T>(AbsBinaryWriter writer, T value);

	public delegate ulong SizeItem<T>(T value);

	private static readonly Dictionary<Type, PrimitiveInfo> TypeToPrimitiveInfo = new Dictionary<Type, PrimitiveInfo>
	{
		{
			typeof(ulong),
			new PrimitiveInfo
			{
				NativeType = typeof(ulong),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadUInt(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, ulong>>)((AbsBinaryWriter arg1, ulong arg2) => WriteUInt(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((ulong arg1) => SerializedSizeOfUInt(arg1))
			}
		},
		{
			typeof(uint),
			new PrimitiveInfo
			{
				NativeType = typeof(uint),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadUInt32(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, uint>>)((AbsBinaryWriter arg1, uint arg2) => WriteUInt32(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((uint arg1) => SerializedSizeOfUInt32(arg1))
			}
		},
		{
			typeof(byte),
			new PrimitiveInfo
			{
				NativeType = typeof(byte),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadByte(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, byte>>)((AbsBinaryWriter arg1, byte arg2) => WriteByte(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((byte arg1) => SerializedSizeOfByte(arg1))
			}
		},
		{
			typeof(Guid),
			new PrimitiveInfo
			{
				NativeType = typeof(Guid),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadGuid(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, Guid>>)((AbsBinaryWriter arg1, Guid arg2) => WriteGuid(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((Guid arg1) => SerializedSizeOfGuid(arg1))
			}
		},
		{
			typeof(string),
			new PrimitiveInfo
			{
				NativeType = typeof(string),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadString(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, string>>)((AbsBinaryWriter arg1, string arg2) => WriteString(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((string arg1) => SerializedSizeOfString(arg1))
			}
		},
		{
			typeof(byte[]),
			new PrimitiveInfo
			{
				NativeType = typeof(byte[]),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadByteArray(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, byte[]>>)((AbsBinaryWriter arg1, byte[] arg2) => WriteByteArray(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((byte[] arg1) => SerializedSizeOfByteArray(arg1))
			}
		},
		{
			typeof(Range),
			new PrimitiveInfo
			{
				NativeType = typeof(Range),
				ItemReadMethod = StaticReflection.GetStaticMethodInfo((AbsBinaryReader arg1) => ReadRange(arg1)),
				ItemWriteMethod = StaticReflection.GetStaticMethodInfo((Expression<Action<AbsBinaryWriter, Range>>)((AbsBinaryWriter arg1, Range arg2) => WriteRange(arg1, arg2))),
				ItemSizeMethod = StaticReflection.GetStaticMethodInfo((Range arg1) => SerializedSizeOfRange(arg1))
			}
		}
	};

	public static readonly MethodInfo ReadListMethod = typeof(Primitives).GetMethod("ReadList");

	public static readonly MethodInfo ReadListAtomMethod = typeof(Primitives).GetMethod("ReadListAtom");

	public static readonly MethodInfo WriteCollectionMethod = typeof(Primitives).GetMethod("WriteCollection");

	public static readonly MethodInfo ReadBitsMethod = StaticReflection.GetMethodInfo((BitReader instance, int arg) => instance.ReadBits(arg));

	public static readonly MethodInfo WriteBitsMethod = StaticReflection.GetMethodInfo((Expression<Action<BitWriter, ulong, int>>)((BitWriter instance, ulong arg1, int arg2) => instance.WriteBits(arg1, arg2)));

	public static PrimitiveInfo GetPrimitiveInfo(Type type)
	{
		if (!TypeToPrimitiveInfo.TryGetValue(type, out var value))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "{0} is not a supported primitive type", new object[1] { type.Name }));
		}
		return value;
	}

	public static void WriteUInt(AbsBinaryWriter writer, ulong value)
	{
		if (value == 0)
		{
			writer.Write((byte)0);
		}
		else if (value <= Utils.MaxValueForBitCount(7))
		{
			BitAccessor64 bitAccessor = default(BitAccessor64);
			bitAccessor[UInt1_8.FieldType] = 1uL;
			bitAccessor[UInt1_8.FieldUInt] = value;
			bitAccessor.WriteBits(writer, 8);
		}
		else if (value <= Utils.MaxValueForBitCount(14))
		{
			BitAccessor64 bitAccessor2 = default(BitAccessor64);
			bitAccessor2[UInt2_16.FieldType] = 2uL;
			bitAccessor2[UInt2_16.FieldUInt] = value;
			bitAccessor2.WriteBits(writer, 16);
		}
		else if (value <= Utils.MaxValueForBitCount(21))
		{
			BitAccessor64 bitAccessor3 = default(BitAccessor64);
			bitAccessor3[UInt3_24.FieldType] = 4uL;
			bitAccessor3[UInt3_24.FieldUInt] = value;
			bitAccessor3.WriteBits(writer, 24);
		}
		else if (value <= Utils.MaxValueForBitCount(28))
		{
			BitAccessor64 bitAccessor4 = default(BitAccessor64);
			bitAccessor4[UInt4_32.FieldType] = 8uL;
			bitAccessor4[UInt4_32.FieldUInt] = value;
			bitAccessor4.WriteBits(writer, 32);
		}
		else if (value <= Utils.MaxValueForBitCount(35))
		{
			BitAccessor64 bitAccessor5 = default(BitAccessor64);
			bitAccessor5[UInt5_40.FieldType] = 16uL;
			bitAccessor5[UInt5_40.FieldUInt] = value;
			bitAccessor5.WriteBits(writer, 40);
		}
		else if (value <= Utils.MaxValueForBitCount(42))
		{
			BitAccessor64 bitAccessor6 = default(BitAccessor64);
			bitAccessor6[UInt6_48.FieldType] = 32uL;
			bitAccessor6[UInt6_48.FieldUInt] = value;
			bitAccessor6.WriteBits(writer, 48);
		}
		else if (value <= Utils.MaxValueForBitCount(49))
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

	public static ulong SerializedSizeOfUInt(ulong value)
	{
		if (value == 0)
		{
			return 1uL;
		}
		if (value <= Utils.MaxValueForBitCount(7))
		{
			return 1uL;
		}
		if (value <= Utils.MaxValueForBitCount(14))
		{
			return 2uL;
		}
		if (value <= Utils.MaxValueForBitCount(21))
		{
			return 3uL;
		}
		if (value <= Utils.MaxValueForBitCount(28))
		{
			return 4uL;
		}
		if (value <= Utils.MaxValueForBitCount(35))
		{
			return 5uL;
		}
		if (value <= Utils.MaxValueForBitCount(42))
		{
			return 6uL;
		}
		if (value <= Utils.MaxValueForBitCount(49))
		{
			return 7uL;
		}
		return 9uL;
	}

	public static ulong ReadUInt(AbsBinaryReader reader)
	{
		reader.StartReadBits();
		reader.ReadBits(8);
		if (reader.Value == 0)
		{
			return 0uL;
		}
		byte b = 1;
		while ((b & reader.Value) == 0)
		{
			b = checked((byte)(b << 1));
		}
		switch (b)
		{
		case 1:
			reader.ReadBits(0);
			return reader[UInt1_8.FieldUInt];
		case 2:
			reader.ReadBits(8);
			return reader[UInt2_16.FieldUInt];
		case 4:
			reader.ReadBits(16);
			return reader[UInt3_24.FieldUInt];
		case 8:
			reader.ReadBits(24);
			return reader[UInt4_32.FieldUInt];
		case 16:
			reader.ReadBits(32);
			return reader[UInt5_40.FieldUInt];
		case 32:
			reader.ReadBits(40);
			return reader[UInt6_48.FieldUInt];
		case 64:
			reader.ReadBits(48);
			return reader[UInt7_56.FieldUInt];
		case 128:
			return reader.ReadUInt64();
		default:
			throw new IOException("Invalid UInt serialization");
		}
	}

	public static void WriteUInt32(AbsBinaryWriter writer, uint value)
	{
		WriteUInt(writer, value);
	}

	public static ulong SerializedSizeOfUInt32(uint value)
	{
		return SerializedSizeOfUInt(value);
	}

	public static uint ReadUInt32(AbsBinaryReader reader)
	{
		ulong num = ReadUInt(reader);
		if (num > uint.MaxValue)
		{
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
		return checked((uint)num);
	}

	public static int ReadInt32(AbsBinaryReader reader, uint maxValue = 2147483647u)
	{
		ulong num = ReadUInt(reader);
		if (num > int.MaxValue || num > maxValue)
		{
			throw new ErrorException(ErrorCodes.InvalidSerialization);
		}
		return checked((int)num);
	}

	public static void WriteByte(AbsBinaryWriter writer, byte value)
	{
		writer.Write(value);
	}

	public static ulong SerializedSizeOfByte(byte value)
	{
		return 1uL;
	}

	public static byte ReadByte(AbsBinaryReader reader)
	{
		return reader.ReadByte();
	}

	public static void WriteGuid(AbsBinaryWriter writer, Guid value)
	{
		writer.Write(value.ToByteArray());
	}

	public static ulong SerializedSizeOfGuid(Guid value)
	{
		return 16uL;
	}

	public static Guid ReadGuid(AbsBinaryReader reader)
	{
		return new Guid(reader.ReadBytes(16));
	}

	public static void WriteRange(AbsBinaryWriter writer, Range value)
	{
		WriteUInt(writer, value.Min);
		WriteUInt(writer, value.Length);
	}

	public static ulong SerializedSizeOfRange(Range value)
	{
		return checked(SerializedSizeOfUInt(value.Min) + SerializedSizeOfUInt(value.Length));
	}

	public static Range ReadRange(AbsBinaryReader reader)
	{
		ulong first = ReadUInt(reader);
		ulong size = ReadUInt(reader);
		return Range.CreateFromFirstAndSize(first, size);
	}

	public static void WriteString(AbsBinaryWriter writer, string value)
	{
		ulong value2 = ((value != null) ? checked((ulong)value.Length) : 0);
		WriteUInt(writer, value2);
		if (value != null)
		{
			writer.Write(Encoding.Unicode.GetBytes(value));
		}
	}

	public static ulong SerializedSizeOfString(string value)
	{
		checked
		{
			ulong num = ((value != null) ? ((ulong)value.Length) : 0);
			return SerializedSizeOfUInt(num) + 2 * num;
		}
	}

	public static string ReadString(AbsBinaryReader reader)
	{
		checked
		{
			int num = (int)ReadUInt(reader);
			return Encoding.Unicode.GetString(reader.ReadBytes(2 * num));
		}
	}

	public static void WriteByteArray(AbsBinaryWriter writer, byte[] array)
	{
		if (array != null)
		{
			WriteUInt(writer, checked((ulong)array.Length));
			writer.Write(array);
		}
		else
		{
			WriteUInt(writer, 0uL);
		}
	}

	public static ulong SerializedSizeOfByteArray(byte[] array)
	{
		if (array != null)
		{
			return checked(SerializedSizeOfUInt((ulong)array.Length) + (ulong)array.Length);
		}
		return SerializedSizeOfUInt(0uL);
	}

	public static byte[] ReadByteArray(AbsBinaryReader reader)
	{
		ulong num = ReadUInt(reader);
		return reader.ReadBytes(checked((int)num));
	}

	public static List<T> ReadList<T>(AbsBinaryReader reader, ReadItem<T> readerDelegate)
	{
		checked
		{
			int num = (int)ReadUInt(reader);
			List<T> list = new List<T>(num);
			for (int i = 0; i < num; i++)
			{
				list.Add(readerDelegate(reader));
			}
			return list;
		}
	}

	public static void WriteCollection<T>(ICollection<T> collection, AbsBinaryWriter writer, WriteItem<T> writerDelegate)
	{
		WriteUInt(writer, checked((ulong)collection.Count));
		foreach (T item in collection)
		{
			writerDelegate(writer, item);
		}
	}

	public static ulong SizeArray<T>(ICollection<T> collection, SizeItem<T> sizerDelegate)
	{
		checked
		{
			ulong num = SerializedSizeOfUInt((ulong)collection.Count);
			foreach (T item in collection)
			{
				num += sizerDelegate(item);
			}
			return num;
		}
	}
}
