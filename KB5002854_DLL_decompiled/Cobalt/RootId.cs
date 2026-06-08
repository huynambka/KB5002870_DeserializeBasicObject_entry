using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[BinarySerializerForThisType(typeof(BinarySerializer))]
[Serializable]
public struct RootId : IEquatable<RootId>, IComparable<RootId>, IBinaryPrimitive
{
	public class BinarySerializer : IBinarySerializer<RootId>
	{
		public void WriteToBinary(CobaltBinaryWriter writer, RootId value)
		{
			RootId.WriteToBinary(writer, value);
		}

		public RootId ReadFromBinary(CobaltBinaryReader reader)
		{
			return RootId.ReadFromBinary(reader);
		}

		public ulong GetBinarySerializedSize(RootId value)
		{
			return RootId.GetBinarySerializedSize(value);
		}
	}

	public readonly ExtendedGuid Value;

	public static readonly ulong StandardSerializedSize = 20uL;

	public bool IsNil => Value.IsNil;

	public static RootId Nil => new RootId(ExtendedGuid.Nil);

	public static RootId Default => new RootId(StaticGuids.DefaultRootId);

	[AutoRandomConstructor]
	public RootId(ExtendedGuid value)
	{
		Value = value;
	}

	public RootId(string rootId)
	{
		Value = new ExtendedGuid(rootId);
	}

	public RootId(byte[] byteArray, int startIndex)
	{
		Value = new ExtendedGuid(byteArray, startIndex);
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((RootId)right);
	}

	public bool Equals(RootId other)
	{
		return Value.Equals(other.Value);
	}

	public int CompareTo(RootId other)
	{
		return Value.CompareTo(other.Value);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(RootId compare1, RootId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(RootId compare1, RootId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		if (IsNil)
		{
			return "Nil";
		}
		if (this == Default)
		{
			return "Default";
		}
		return Value.ToString();
	}

	public byte[] ToByteArray()
	{
		return Value.ToByteArray();
	}

	public void ToByteArray(byte[] destArray, int destIndex)
	{
		Value.ToByteArray(destArray, destIndex);
	}

	public static RootId New()
	{
		return new RootId(ExtendedGuid.New());
	}

	public static RootId New(ExtendedGuid.Allocator allocator)
	{
		return new RootId(ExtendedGuid.New(allocator));
	}

	public static ExtendedGuid ToExtendedGuid(RootId rootId)
	{
		return rootId.Value;
	}

	public static RootId FromExtendedGuid(ExtendedGuid rootId)
	{
		return new RootId(rootId);
	}

	public static RootId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new RootId(ExtendedGuid.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, RootId value)
	{
		ExtendedGuid.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(RootId value)
	{
		return ExtendedGuid.GetBinarySerializedSize(value.Value);
	}
}
