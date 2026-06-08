using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt.CellStorage;

public abstract class ObjectPartitionBase : IEquatable<ObjectPartitionBase>
{
	public ObjectPartitionId ObjectPartitionId { get; private set; }

	public PartitionId PartitionId => ObjectPartitionId.PartitionId;

	public ImmutableList<ObjectId> ObjectReferences { get; private set; }

	public ObjectChangeFrequency ChangeFrequency { get; set; }

	protected ObjectPartitionBase(ObjectPartitionId objectPartitionId, ImmutableList<ObjectId> objectReferences, ObjectChangeFrequency objectChangeFrequency)
	{
		ObjectPartitionId = objectPartitionId;
		ObjectReferences = objectReferences;
		ChangeFrequency = objectChangeFrequency;
	}

	public abstract Atom GetData();

	public abstract IList<CellNodeX> GetCellReferences();

	public virtual int GetContentHash()
	{
		return Hashing.CombineHashes(ObjectPartitionId.GetHashCode(), (int)ChangeFrequency, Hashing.CombineHashes(((IEnumerable<ObjectId>)ObjectReferences).Select((ObjectId x) => x.GetHashCode()).ToArray()));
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
		return Equals((ObjectPartitionBase)obj);
	}

	public bool Equals(ObjectPartitionBase other)
	{
		if (other == null)
		{
			return false;
		}
		if (ObjectPartitionId != other.ObjectPartitionId)
		{
			return false;
		}
		if (ChangeFrequency != other.ChangeFrequency)
		{
			return false;
		}
		if (!((IEnumerable<ObjectId>)ObjectReferences).SequenceEqual((IEnumerable<ObjectId>)other.ObjectReferences))
		{
			return false;
		}
		if (!(from x in GetCellReferences()
			select x.CellId).SequenceEqual(from x in other.GetCellReferences()
			select x.CellId))
		{
			return false;
		}
		return Bytes.AreEqualBytes(GetData(), other.GetData());
	}

	public override int GetHashCode()
	{
		return GetContentHash();
	}
}
