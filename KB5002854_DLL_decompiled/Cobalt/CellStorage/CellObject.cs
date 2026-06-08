using System;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.CellStorage;

public abstract class CellObject : IEquatable<CellObject>
{
	public ObjectId ObjectId { get; private set; }

	public abstract IEnumerable<ObjectPartition> Objects { get; }

	public virtual IEnumerable<ObjectId> ObjectReferences => Objects.SelectMany((ObjectPartition x) => (IEnumerable<ObjectId>)x.ObjectReferences);

	public virtual IEnumerable<CellId> CellIdReferences => Objects.SelectMany((ObjectPartition x) => x.CellReferences.Select((CellNodeX y) => y.CellId));

	protected CellObject(ObjectId id)
	{
		ObjectId = id;
	}

	public abstract ObjectPartition GetObjectPartition(PartitionId partitionId);

	public abstract bool HavePartition(PartitionId partitionId);

	public bool HasObject(ObjectPartitionId objectPartitionId)
	{
		if (objectPartitionId.ObjectId == ObjectId)
		{
			return HavePartition(objectPartitionId.PartitionId);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (GetType() != obj.GetType())
		{
			return false;
		}
		return Equals((CellObject)obj);
	}

	public bool Equals(CellObject other)
	{
		if (other == null)
		{
			return false;
		}
		if (ObjectId != other.ObjectId)
		{
			return false;
		}
		return new HashSet<ObjectPartitionBase>(Objects).SetEquals(other.Objects);
	}

	public override int GetHashCode()
	{
		return Hashing.Hash(Objects);
	}

	public override string ToString()
	{
		return $"ObjectId: {ObjectId}";
	}
}
