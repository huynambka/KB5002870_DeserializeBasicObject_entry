using System;

namespace Cobalt;

public class IndexTypeEntry : IndexEntryBase, IEquatable<IndexTypeEntry>
{
	private DataElementGraphNodeId _nodeId;

	public IndexNodeType IndexNodeType { get; private set; }

	public override DataElementGraphNodeId NodeId => _nodeId;

	public IndexTypeEntry(DataElementGraphNodeId nodeId, IndexNodeType type, SerialNumber serialNumber)
		: base(serialNumber)
	{
		_nodeId = nodeId;
		IndexNodeType = type;
	}

	public bool Equals(IndexTypeEntry other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return IndexNodeType == other.IndexNodeType;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((IndexEntry)obj);
	}

	public override bool Equals(IndexEntryBase obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((IndexEntry)obj);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.SerialNumber.GetHashCode(), IndexNodeType.GetHashCode());
	}

	public static bool operator ==(IndexTypeEntry compare1, IndexTypeEntry compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if (!object.ReferenceEquals(compare1, null))
		{
			return compare1.Equals(compare2);
		}
		return false;
	}

	public static bool operator !=(IndexTypeEntry compare1, IndexTypeEntry compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if (!object.ReferenceEquals(compare1, null))
		{
			return !compare1.Equals(compare2);
		}
		return true;
	}
}
