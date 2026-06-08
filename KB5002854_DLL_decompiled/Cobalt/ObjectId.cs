using System;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Serializable]
public struct ObjectId : IEquatable<ObjectId>, IComparable<ObjectId>, IBinaryPrimitive
{
	public readonly ExtendedGuid Value;

	public static readonly ulong StandardSerializedSize = 20uL;

	public bool IsNil => Value.IsNil;

	public static ObjectId Nil => new ObjectId(ExtendedGuid.Nil);

	[AutoRandomConstructor]
	public ObjectId(ExtendedGuid value)
	{
		Value = value;
	}

	public ObjectId(string objectId)
	{
		Value = new ExtendedGuid(objectId);
	}

	public ObjectId(byte[] byteArray, int startIndex)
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
		return Equals((ObjectId)right);
	}

	public bool Equals(ObjectId other)
	{
		return Value.Equals(other.Value);
	}

	public int CompareTo(ObjectId other)
	{
		return Value.CompareTo(other.Value);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(ObjectId compare1, ObjectId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(ObjectId compare1, ObjectId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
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

	public static ObjectId New()
	{
		return new ObjectId(ExtendedGuid.New());
	}

	public static ObjectId New(ExtendedGuid.Allocator allocator)
	{
		return new ObjectId(ExtendedGuid.New(allocator));
	}

	public static ExtendedGuid ToExtendedGuid(ObjectId objectId)
	{
		return objectId.Value;
	}

	public static ObjectId FromExtendedGuid(ExtendedGuid objectId)
	{
		return new ObjectId(objectId);
	}

	public static ObjectId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new ObjectId(ExtendedGuid.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ObjectId value)
	{
		ExtendedGuid.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(ObjectId value)
	{
		return ExtendedGuid.GetBinarySerializedSize(value.Value);
	}
}
