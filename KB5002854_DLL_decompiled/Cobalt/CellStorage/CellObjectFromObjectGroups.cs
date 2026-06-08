using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt.CellStorage;

public class CellObjectFromObjectGroups : CellObject
{
	private readonly IList<Tuple<PartitionId, ObjectGroupNode>> _partitionToObjectGroup;

	internal IList<Tuple<PartitionId, ObjectGroupNode>> PartitionToObjectGroups => _partitionToObjectGroup;

	public IEnumerable<CellNodeX> CellReferences => _partitionToObjectGroup.SelectMany((Tuple<PartitionId, ObjectGroupNode> tuple) => tuple.Item2.GetObject(new ObjectPartitionId(base.ObjectId, tuple.Item1)).CellReferences);

	public override IEnumerable<ObjectPartition> Objects => _partitionToObjectGroup.Select((Tuple<PartitionId, ObjectGroupNode> x) => GetObjectPartition(x.Item1));

	public override IEnumerable<ObjectId> ObjectReferences => _partitionToObjectGroup.SelectMany((Tuple<PartitionId, ObjectGroupNode> tuple) => (IEnumerable<ObjectId>)tuple.Item2.GetObject(new ObjectPartitionId(base.ObjectId, tuple.Item1)).ObjectReferences);

	public CellObjectFromObjectGroups(ObjectId objectId, IList<Tuple<PartitionId, ObjectGroupNode>> partitionToObjectGroup)
		: base(objectId)
	{
		if (partitionToObjectGroup.Select((Tuple<PartitionId, ObjectGroupNode> x) => x.Item1).Distinct().Count() < partitionToObjectGroup.Count)
		{
			throw new ArgumentException();
		}
		_partitionToObjectGroup = partitionToObjectGroup;
	}

	internal ObjectGroupNode GetObjectPartitionObjectGroup(PartitionId partitionId)
	{
		return _partitionToObjectGroup.Single((Tuple<PartitionId, ObjectGroupNode> x) => x.Item1 == partitionId, ErrorValue.InvalidObject).Item2;
	}

	public override ObjectPartition GetObjectPartition(PartitionId partitionId)
	{
		ObjectGroupNode objectPartitionObjectGroup = GetObjectPartitionObjectGroup(partitionId);
		return objectPartitionObjectGroup.GetObject(new ObjectPartitionId(base.ObjectId, partitionId));
	}

	public override bool HavePartition(PartitionId partitionId)
	{
		return _partitionToObjectGroup.Any((Tuple<PartitionId, ObjectGroupNode> x) => x.Item1 == partitionId);
	}
}
