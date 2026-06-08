using System;

namespace Cobalt;

[Serializable]
public struct RootAndObjectId : IEquatable<RootAndObjectId>, IComparable<RootAndObjectId>
{
	private readonly RootId _rootId;

	private readonly ObjectId _objectId;

	public RootId RootId => _rootId;

	public ObjectId ObjectId => _objectId;

	public RootAndObjectId(RootId rootId, ObjectId objectId)
	{
		_rootId = rootId;
		_objectId = objectId;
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
		return Equals((RootAndObjectId)right);
	}

	public bool Equals(RootAndObjectId other)
	{
		if (_rootId.Equals(other._rootId))
		{
			return _objectId.Equals(other.ObjectId);
		}
		return false;
	}

	public int CompareTo(RootAndObjectId other)
	{
		int num = RootId.CompareTo(other.RootId);
		if (num != 0)
		{
			return num;
		}
		return ObjectId.CompareTo(other.ObjectId);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_rootId.GetHashCode(), _objectId.GetHashCode());
	}

	public static bool operator ==(RootAndObjectId compare1, RootAndObjectId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(RootAndObjectId compare1, RootAndObjectId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return string.Concat(RootId, ":", ObjectId);
	}
}
