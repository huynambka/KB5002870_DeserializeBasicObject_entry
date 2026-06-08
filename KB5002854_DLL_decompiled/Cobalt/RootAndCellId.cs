using System;

namespace Cobalt;

[Serializable]
public struct RootAndCellId : IEquatable<RootAndCellId>, IComparable<RootAndCellId>
{
	private readonly RootId _rootId;

	private readonly CellId _cellId;

	public RootId RootId => _rootId;

	public CellId CellId => _cellId;

	public RootAndCellId(RootId rootId, CellId cellId)
	{
		_rootId = rootId;
		_cellId = cellId;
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
		return Equals((RootAndCellId)right);
	}

	public bool Equals(RootAndCellId other)
	{
		if (_rootId.Equals(other))
		{
			return _cellId.Equals(other);
		}
		return false;
	}

	public int CompareTo(RootAndCellId other)
	{
		int num = RootId.CompareTo(other.RootId);
		if (num != 0)
		{
			return num;
		}
		return CellId.CompareTo(other.CellId);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_rootId.GetHashCode(), _cellId.GetHashCode());
	}

	public static bool operator ==(RootAndCellId compare1, RootAndCellId compare2)
	{
		return compare1.Equals(compare2);
	}

	public static bool operator !=(RootAndCellId compare1, RootAndCellId compare2)
	{
		return !compare1.Equals(compare2);
	}

	public override string ToString()
	{
		return string.Concat(RootId, ":", CellId);
	}
}
