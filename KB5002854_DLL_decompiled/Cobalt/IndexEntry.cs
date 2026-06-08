using System;
using Cobalt.Base;

namespace Cobalt;

public class IndexEntry : IndexEntryBase, IEquatable<IndexEntry>, IComparable<IndexEntry>
{
	public override DataElementGraphNodeId NodeId => Edge.SourceNodeId;

	public IndexNodeEdge Edge { get; private set; }

	public IndexNodeType IndexNodeType { get; private set; }

	public IndexNodeId IndexNodeId => Edge.SourceNodeId.AsIndexNodeId;

	public ulong StandardSerializedSize => Edge.StandardSerializedSize;

	public static IndexEntry ForRoot(DataElementGraphNodeId targetNodeId, SerialNumber? serialNumber = null)
	{
		return new IndexEntry(targetNodeId, serialNumber);
	}

	private IndexEntry(DataElementGraphNodeId targetNodeId, SerialNumber? serialNumber = null)
		: base(serialNumber ?? SerialNumber.New())
	{
		Edge = IndexNodeEdge.CreateRoot(targetNodeId, base.SerialNumber);
		IndexNodeType = IndexNodeType.Root;
	}

	public IndexEntry(DataElementGraphNodeId sourceNodeId, BinaryId edgeId, DataElementGraphNodeId targetNodeId, IndexNodeType type, SerialNumber? serialNumber = null)
		: base(serialNumber ?? SerialNumber.New())
	{
		Edge = new IndexNodeEdge(sourceNodeId, targetNodeId, edgeId, base.SerialNumber);
		IndexNodeType = type;
	}

	public IndexEntry(IndexNodeEdge edge, IndexNodeType type)
		: base(edge.SerialNumber)
	{
		Edge = edge;
		IndexNodeType = type;
	}

	public IndexEntry ChangeSerialNumber(SerialNumber serialNumber)
	{
		return new IndexEntry(Edge.SourceNodeId, Edge.EdgeId, Edge.TargetNodeId, IndexNodeType, serialNumber);
	}

	public static IndexEntry ForCell(CellId cellId, DataElementId dataElementId, SerialNumber? serialNumber = null)
	{
		return new IndexEntry(new DataElementGraphNodeId(new IndexNodeId(cellId)), BinaryId.Nil, new DataElementGraphNodeId(dataElementId), IndexNodeType.CellId, serialNumber);
	}

	public static IndexEntry ForRevision(RevisionId revisionId, DataElementId dataElementId, SerialNumber? serialNumber = null)
	{
		return new IndexEntry(new DataElementGraphNodeId(new IndexNodeId(revisionId)), BinaryId.Nil, new DataElementGraphNodeId(dataElementId), IndexNodeType.RevisionId, serialNumber);
	}

	public bool Equals(IndexEntry other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (Edge == other.Edge)
		{
			return IndexNodeType == other.IndexNodeType;
		}
		return false;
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
		return Hashing.CombineHashes(base.SerialNumber.GetHashCode(), Edge.GetHashCode(), IndexNodeType.GetHashCode());
	}

	public static bool operator ==(IndexEntry compare1, IndexEntry compare2)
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

	public static bool operator !=(IndexEntry compare1, IndexEntry compare2)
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

	public int CompareTo(IndexEntry other)
	{
		if (other == null)
		{
			throw new ArgumentNullException();
		}
		return IndexNodeId.CompareTo(other.IndexNodeId);
	}

	public override string ToString()
	{
		return Edge.ToString();
	}
}
