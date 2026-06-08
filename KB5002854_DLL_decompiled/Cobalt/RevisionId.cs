using System;
using Cobalt.Base.IO;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Serializable]
public struct RevisionId : IEquatable<RevisionId>, IComparable<RevisionId>, IBinaryPrimitive
{
	public readonly ExtendedGuid Value;

	public static readonly ulong StandardSerializedSize = 20uL;

	public bool IsNil => Value.IsNil;

	public static RevisionId Nil => new RevisionId(ExtendedGuid.Nil);

	[AutoRandomConstructor]
	public RevisionId(ExtendedGuid value)
	{
		Value = value;
	}

	public RevisionId(string revisionId)
	{
		Value = new ExtendedGuid(revisionId);
	}

	public RevisionId(byte[] byteArray, int startIndex)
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
		return Equals((RevisionId)right);
	}

	public bool Equals(RevisionId other)
	{
		return Value.Equals(other.Value);
	}

	public int CompareTo(RevisionId other)
	{
		return Value.CompareTo(other.Value);
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(RevisionId compare1, RevisionId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(RevisionId compare1, RevisionId compare2)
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

	public static RevisionId New()
	{
		return new RevisionId(ExtendedGuid.New());
	}

	public static RevisionId New(ExtendedGuid.Allocator allocator)
	{
		return new RevisionId(ExtendedGuid.New(allocator));
	}

	public static ExtendedGuid ToExtendedGuid(RevisionId revisionId)
	{
		return revisionId.Value;
	}

	public static RevisionId FromExtendedGuid(ExtendedGuid dataElementId)
	{
		return new RevisionId(dataElementId);
	}

	public static RevisionId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new RevisionId(ExtendedGuid.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, RevisionId value)
	{
		ExtendedGuid.WriteToBinary(writer, value.Value);
	}

	public static ulong GetBinarySerializedSize(RevisionId value)
	{
		return ExtendedGuid.GetBinarySerializedSize(value.Value);
	}
}
