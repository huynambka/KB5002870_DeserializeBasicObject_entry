using System;
using Cobalt.Base.IO;

namespace Cobalt;

[Serializable]
public struct ObjectPartitionId : IEquatable<ObjectPartitionId>, IComparable<ObjectPartitionId>, IBinaryPrimitive
{
	private readonly ObjectId _objectId;

	private readonly PartitionId _partitionId;

	public ObjectId ObjectId => _objectId;

	public PartitionId PartitionId => _partitionId;

	public ObjectPartitionId(ObjectId objectId, PartitionId partitionId)
	{
		_objectId = objectId;
		_partitionId = partitionId;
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
		return Equals((ObjectPartitionId)right);
	}

	public bool Equals(ObjectPartitionId other)
	{
		if (_objectId.Equals(other._objectId))
		{
			return _partitionId == other._partitionId;
		}
		return false;
	}

	public int CompareTo(ObjectPartitionId other)
	{
		int num = _objectId.CompareTo(other._objectId);
		if (num != 0)
		{
			return num;
		}
		if (_partitionId < other._partitionId)
		{
			return -1;
		}
		if (_partitionId > other._partitionId)
		{
			return 1;
		}
		return 0;
	}

	public override int GetHashCode()
	{
		return (int)(_objectId.GetHashCode() + _partitionId);
	}

	public static bool operator ==(ObjectPartitionId compare1, ObjectPartitionId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(ObjectPartitionId compare1, ObjectPartitionId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return string.Concat(ObjectId, ":", PartitionId);
	}

	public static ObjectPartitionId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new ObjectPartitionId(ObjectId.ReadFromBinary(reader), (PartitionId)checked((int)UInt64BinarySerializer.ReadFromBinary(reader)));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ObjectPartitionId value)
	{
		ObjectId.WriteToBinary(writer, value.ObjectId);
		UInt64BinarySerializer.WriteToBinary(writer, checked((ulong)value.PartitionId));
	}

	public static ulong GetBinarySerializedSize(ObjectPartitionId value)
	{
		return checked(ObjectId.GetBinarySerializedSize(value.ObjectId) + UInt64BinarySerializer.GetBinarySerializedSize((ulong)value.PartitionId));
	}
}
