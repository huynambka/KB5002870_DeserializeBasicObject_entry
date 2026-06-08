using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.Base;

[BinarySerializerForThisType(typeof(BinarySerializer))]
public struct BinaryId : IEquatable<BinaryId>, IComparable<BinaryId>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<BinaryId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, BinaryId value)
		{
			BinaryId.WriteToBinary(writer, value);
		}

		public BinaryId ReadFromBinary(CobaltBinaryReader reader)
		{
			return BinaryId.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(BinaryId value)
		{
			return BinaryId.GetBinarySerializedSize(value);
		}
	}

	public class ToLegacyByteArrayBinarySerializerImpl : IBinarySerializer<BinaryId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, BinaryId value)
		{
			ByteArrayBinarySerializer.WriteToBinary(writer, value.ToLegacyByteArray());
		}

		public BinaryId ReadFromBinary(CobaltBinaryReader reader)
		{
			return FromGuidFollowedByUInt32Postfix(ByteArrayBinarySerializer.ReadFromBinary(reader));
		}

		public ulong GetBinarySerializedSize(BinaryId value)
		{
			return checked(UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.Length) + (ulong)value.Length);
		}
	}

	public readonly ImmutableByteArray ByteArrayComponent;

	public readonly uint? UIntPostfix;

	public static readonly BinaryId Nil = default(BinaryId);

	public static readonly IBinarySerializer<BinaryId> ToLegacyByteArrayBinarySerializer = new ToLegacyByteArrayBinarySerializerImpl();

	public bool IsDateTime => IsInt64;

	public bool IsUInt32 => Length == 4;

	public bool IsInt32 => Length == 4;

	public bool IsUInt64 => Length == 8;

	public bool IsInt64 => Length == 8;

	public bool IsExtendedGuid
	{
		get
		{
			if (!IsNil)
			{
				return Length == 20;
			}
			return true;
		}
	}

	public ExtendedGuid AsExtendedGuid
	{
		get
		{
			if (IsNil)
			{
				return ExtendedGuid.Nil;
			}
			if (UIntPostfix.HasValue)
			{
				if (ByteArrayComponent.Length == 16)
				{
					return new ExtendedGuid(new ArrayGuid(ByteArrayComponent), UIntPostfix.Value);
				}
			}
			else if (ByteArrayComponent.Length == 20)
			{
				return new ExtendedGuid(new ArrayGuid(ByteArrayComponent, 0), UIntEncoding.GetUInt32FromBigEndianBytes(ByteArrayComponent, 16));
			}
			throw new InvalidOperationException("Not an extended guid");
		}
	}

	public bool IsExtendedGuidPair => Length == 40;

	public int Length
	{
		get
		{
			if (!UIntPostfix.HasValue)
			{
				return ByteArrayComponent.Length;
			}
			return checked(ByteArrayComponent.Length + 4);
		}
	}

	public bool IsNil
	{
		get
		{
			if (ByteArrayComponent.WasConstructedFromNull)
			{
				return !UIntPostfix.HasValue;
			}
			return false;
		}
	}

	public ulong StandardSerializedSize => checked((ulong)Length);

	public BinaryId(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException();
		}
		ByteArrayComponent = new ImmutableByteArray(bytes);
		UIntPostfix = null;
	}

	public BinaryId(IEnumerable<byte> bytes)
		: this(bytes.ToArray())
	{
	}

	public BinaryId(Atom atom)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		byte[] array = new byte[atom.Length];
		int num = atom.ReadIfPossible(0L, array, 0, checked((int)atom.Length));
		if (num != atom.Length)
		{
			throw new InvalidOperationException();
		}
		ByteArrayComponent = new ImmutableByteArray(array);
		UIntPostfix = null;
	}

	public BinaryId(ArrayGuid guid)
	{
		ByteArrayComponent = new ImmutableByteArray(guid.ByteArray);
		UIntPostfix = null;
	}

	public BinaryId(byte[] bytes, uint? postfix)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException();
		}
		ByteArrayComponent = new ImmutableByteArray(bytes);
		UIntPostfix = postfix;
	}

	public BinaryId(string str, Encoding encoding)
		: this((encoding ?? Encoding.UTF8).GetBytes(str))
	{
	}

	public BinaryId(string str)
		: this(str, Encoding.UTF8)
	{
	}

	public string GetAsText(Encoding encoding)
	{
		return encoding.GetString(ToByteArray());
	}

	public BinaryId(DateTime value)
		: this(value.Ticks)
	{
	}

	public DateTime GetAsDateTime(DateTimeKind kind)
	{
		return new DateTime(GetAsInt64(), kind);
	}

	public BinaryId(uint value)
		: this(UIntEncoding.GetBigEndianBytes(value))
	{
	}

	public uint GetAsUInt32()
	{
		if (Length != 4)
		{
			throw new InvalidOperationException("Not an UInt32");
		}
		return UIntEncoding.GetUInt32FromBigEndianBytes(ToByteArray(), 0);
	}

	public BinaryId(int value)
		: this(UIntEncoding.GetBigEndianBytes(value))
	{
	}

	public int GetAsInt32()
	{
		if (Length != 4)
		{
			throw new InvalidOperationException("Not an Int32");
		}
		return UIntEncoding.GetInt32FromBigEndianBytes(ToByteArray(), 0);
	}

	public BinaryId(ulong value)
		: this(UIntEncoding.GetBigEndianBytes(value))
	{
	}

	public ulong GetAsUInt64()
	{
		if (Length != 8)
		{
			throw new InvalidOperationException("Not an UInt64");
		}
		return UIntEncoding.GetUInt64FromBigEndianBytes(ToByteArray(), 0);
	}

	public BinaryId(long value)
		: this(UIntEncoding.GetBigEndianBytes(value))
	{
	}

	public long GetAsInt64()
	{
		if (Length != 8)
		{
			throw new InvalidOperationException("Not an Int64");
		}
		return UIntEncoding.GetInt64FromBigEndianBytes(ToByteArray(), 0);
	}

	public BinaryId(ExtendedGuid extendedGuid)
	{
		if (extendedGuid.IsNil)
		{
			ByteArrayComponent = new ImmutableByteArray(null);
			UIntPostfix = null;
		}
		else
		{
			ByteArrayComponent = new ImmutableByteArray(extendedGuid.Guid.ByteArray);
			UIntPostfix = extendedGuid.Integer;
		}
	}

	public BinaryId(ExtendedGuid extendedGuid1, ExtendedGuid extendedGuid2)
	{
		byte[] array = new byte[40];
		extendedGuid1.ToByteArray(array, 0);
		extendedGuid2.ToByteArray(array, 20);
		ByteArrayComponent = new ImmutableByteArray(array);
		UIntPostfix = null;
	}

	public Tuple<ExtendedGuid, ExtendedGuid> AsExtendedGuidPair()
	{
		byte[] array = ToLegacyByteArray();
		if (array.Length != 40)
		{
			throw new InvalidOperationException();
		}
		return new Tuple<ExtendedGuid, ExtendedGuid>(new ExtendedGuid(array), new ExtendedGuid(array, 20));
	}

	[RandomFactory]
	public static BinaryId CreateRandom(Random random)
	{
		if (random.Next(0, 9) <= 0)
		{
			return Nil;
		}
		return new BinaryId(ExtendedGuid.New());
	}

	public static BinaryId FromGuidFollowedByUInt32Postfix(byte[] bytes)
	{
		if (bytes.Length == 20)
		{
			return new BinaryId(new ExtendedGuid(bytes));
		}
		return new BinaryId(bytes);
	}

	public static BinaryId New()
	{
		return new BinaryId(ExtendedGuid.New());
	}

	public byte[] ToByteArray()
	{
		if (UIntPostfix.HasValue)
		{
			byte[] array = new byte[checked(ByteArrayComponent.Length + 4)];
			Buffer.BlockCopy((byte[])ByteArrayComponent, 0, array, 0, ByteArrayComponent.Length);
			UIntEncoding.GetBigEndianBytes(array, ByteArrayComponent.Length, UIntPostfix.Value);
			return array;
		}
		return ByteArrayComponent;
	}

	public byte[] ToLegacyByteArray()
	{
		if (UIntPostfix.HasValue)
		{
			byte[] array = new byte[checked(ByteArrayComponent.Length + 4)];
			Buffer.BlockCopy((byte[])ByteArrayComponent, 0, array, 0, ByteArrayComponent.Length);
			if (ByteArrayComponent.Length == 16)
			{
				UIntEncoding.GetLittleEndianBytes(array, ByteArrayComponent.Length, UIntPostfix.Value);
			}
			else
			{
				UIntEncoding.GetBigEndianBytes(array, ByteArrayComponent.Length, UIntPostfix.Value);
			}
			return array;
		}
		if (ByteArrayComponent.Length == 20)
		{
			byte[] array2 = new byte[20];
			Buffer.BlockCopy((byte[])ByteArrayComponent, 0, array2, 0, 16);
			UIntEncoding.GetLittleEndianBytes(array2, 16, UIntEncoding.GetUInt32FromBigEndianBytes(ByteArrayComponent, 16));
			return array2;
		}
		return ByteArrayComponent;
	}

	public override string ToString()
	{
		if (IsNil)
		{
			return "Nil";
		}
		if (IsExtendedGuid)
		{
			return AsExtendedGuid.ToString();
		}
		return new BytesDump(ToByteArray(), readAll: true).ToString();
	}

	public bool Equals(BinaryId other)
	{
		if (UIntPostfix.HasValue == other.UIntPostfix.HasValue)
		{
			if (UIntPostfix == other.UIntPostfix)
			{
				return ByteArrayUtils.AreEqualBytes(ByteArrayComponent, other.ByteArrayComponent);
			}
			return false;
		}
		byte[] array;
		uint value;
		byte[] array2;
		if (UIntPostfix.HasValue)
		{
			array = ByteArrayComponent;
			value = UIntPostfix.Value;
			array2 = other.ByteArrayComponent;
		}
		else
		{
			array = other.ByteArrayComponent;
			value = other.UIntPostfix.Value;
			array2 = ByteArrayComponent;
		}
		if (checked(array.Length + 4) != array2.Length)
		{
			return false;
		}
		if (!ByteArrayUtils.AreEqualBytes(array, 0, array2, 0, array.Length))
		{
			return false;
		}
		return UIntEncoding.GetUInt32FromBigEndianBytes(array2, array.Length) == value;
	}

	public int CompareTo(BinaryId other)
	{
		if (UIntPostfix.HasValue == other.UIntPostfix.HasValue)
		{
			int num = ByteArrayUtils.CompareTo(ByteArrayComponent, other.ByteArrayComponent);
			if (num != 0)
			{
				return num;
			}
			if (UIntPostfix.HasValue)
			{
				if (UIntPostfix < other.UIntPostfix)
				{
					return -1;
				}
				if (UIntPostfix > other.UIntPostfix)
				{
					return 1;
				}
			}
			return 0;
		}
		return ByteArrayUtils.CompareTo(ToByteArray(), other.ToByteArray());
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is BinaryId)
		{
			return Equals((BinaryId)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int num = (int)Crc32.ComputeChecksum(ByteArrayComponent);
		if (UIntPostfix.HasValue)
		{
			num = (int)Crc32.ComputeChecksum(UIntPostfix.Value, (uint)num, bigEndian: true);
		}
		return num;
	}

	public static bool operator ==(BinaryId left, BinaryId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(BinaryId left, BinaryId right)
	{
		return !left.Equals(right);
	}

	public static BinaryId ReadFromBinary(CobaltBinaryReader reader)
	{
		BitVector64 first8Bits = reader.ReadBits(8);
		if (first8Bits.Value == 0)
		{
			return Nil;
		}
		byte b = 1;
		checked
		{
			while ((b & first8Bits.Value) == 0)
			{
				b <<= 1;
			}
			if (b != 16)
			{
				return new BinaryId(ExtendedGuid.ReadFromBinary(reader, first8Bits, b));
			}
			uint? postfix = (((first8Bits.Value & 0x20) != 0) ? new uint?(UInt32BinarySerializer.ReadFromBinary(reader)) : ((uint?)null));
			uint num = UInt32BinarySerializer.ReadFromBinary(reader);
			return new BinaryId(reader.ReadBytes((int)num), postfix);
		}
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, BinaryId value)
	{
		if (value.IsExtendedGuid)
		{
			ExtendedGuid.WriteToBinary(writer, value.AsExtendedGuid);
			return;
		}
		byte b = 16;
		checked
		{
			if (value.UIntPostfix.HasValue)
			{
				b |= 0x20;
			}
			writer.Write(b);
			if (value.UIntPostfix.HasValue)
			{
				UInt32BinarySerializer.WriteToBinary(writer, value.UIntPostfix.Value);
			}
			UInt32BinarySerializer.WriteToBinary(writer, (uint)value.ByteArrayComponent.Length);
			writer.Write(value.ByteArrayComponent);
		}
	}

	public static ulong GetBinarySerializedSize(BinaryId value)
	{
		if (value.IsExtendedGuid)
		{
			return ExtendedGuid.GetBinarySerializedSize(value.AsExtendedGuid);
		}
		ulong num = 1uL;
		checked
		{
			num += UInt32BinarySerializer.GetBinarySerializedSize((uint)value.ByteArrayComponent.Length);
			if (value.UIntPostfix.HasValue)
			{
				num += UInt32BinarySerializer.GetBinarySerializedSize(value.UIntPostfix.Value);
			}
			return num + (ulong)value.ByteArrayComponent.Length;
		}
	}
}
