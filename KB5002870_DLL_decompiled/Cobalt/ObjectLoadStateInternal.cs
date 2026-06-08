using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.IO;

namespace Cobalt;

internal class ObjectLoadStateInternal : ObjectLoadState
{
	private readonly ObjectId _objectId;

	private readonly Dictionary<PartitionId, Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>> _states;

	public IEnumerable<Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>> ObjectStates => _states.Values;

	public IEnumerable<DataElementId> ObjectGroupsContainingThisObject => _states.Values.Select((Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> tuple) => tuple.Item2.Id);

	public bool HasIncompleteState
	{
		get
		{
			if (!_states.TryGetValue(PartitionId.Default, out var value))
			{
				return true;
			}
			ObjectStateInObjectGroup item = value.Item1;
			return !item.IsCompleteState;
		}
	}

	public ObjectLoadStateInternal(ObjectId objectId)
	{
		_objectId = objectId;
		_states = new Dictionary<PartitionId, Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>>();
	}

	public void AddObjectState(ObjectStateInObjectGroup objectState, DataElementGraph.ObjectGroupNode objectGroupNode)
	{
		if (_objectId != objectState.ObjectId)
		{
			throw new ArgumentException("objectState does not correspond to this object");
		}
		_states.Add(objectState.PartitionId, new Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>(objectState, objectGroupNode));
	}

	public override Atom GetDataForPartition(PartitionId partitionId)
	{
		if (!TryGetDataForPartition(partitionId, out var data))
		{
			throw new ErrorExceptionTag(23659808u, ErrorValue.InvalidObject);
		}
		return data;
	}

	public override bool TryGetDataForPartition(PartitionId partitionId, out Atom data)
	{
		data = null;
		if (!_states.TryGetValue(partitionId, out var value))
		{
			return false;
		}
		ObjectStateInObjectGroup objectStateInObjectGroup = value.Item1;
		DataElementGraph.ObjectGroupNode item = value.Item2;
		if (!objectStateInObjectGroup.IsCompleteState)
		{
			item.EnsureDataElementFullyPopulated();
			objectStateInObjectGroup = item.TheObjectGroup.GetObjectState(objectStateInObjectGroup.ObjectPartitionId);
			value = new Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>(objectStateInObjectGroup, item);
			_states[partitionId] = value;
		}
		if (!(objectStateInObjectGroup is ObjectStateInlinedData objectStateInlinedData))
		{
			return false;
		}
		data = objectStateInlinedData.Data;
		return true;
	}

	public override int GetCountOfObjectReferencesForPartition(PartitionId partitionId)
	{
		if (!_states.TryGetValue(partitionId, out var value))
		{
			return -1;
		}
		return value.Item1.ObjectRefs.Count;
	}

	public override int GetCountOfCellReferencesForPartition(PartitionId partitionId)
	{
		if (!_states.TryGetValue(partitionId, out var value))
		{
			return -1;
		}
		return value.Item1.CellRefs.Count;
	}

	public override bool TryGetOdbIdForPartition(PartitionId partitionId, out DataElementId odbId)
	{
		odbId = DataElementId.Nil;
		if (!_states.TryGetValue(partitionId, out var value))
		{
			return false;
		}
		ObjectStateInObjectGroup objectStateInObjectGroup = value.Item1;
		DataElementGraph.ObjectGroupNode item = value.Item2;
		if (!objectStateInObjectGroup.IsCompleteState)
		{
			item.EnsureDataElementFullyPopulated();
			objectStateInObjectGroup = item.TheObjectGroup.GetObjectState(objectStateInObjectGroup.ObjectPartitionId);
			value = new Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>(objectStateInObjectGroup, item);
			_states[partitionId] = value;
		}
		if (!(objectStateInObjectGroup is ObjectStateOdbData objectStateOdbData))
		{
			return false;
		}
		odbId = objectStateOdbData.OdbId;
		return true;
	}

	public void AddToRevisionBuilder(DataElementGraph.RevisionBuilder revisionBuilder, bool addIfHasObjectGroup)
	{
		foreach (Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> objectState in ObjectStates)
		{
			ObjectStateInObjectGroup item = objectState.Item1;
			DataElementGraph.ObjectGroupNode item2 = objectState.Item2;
			if (item2 == null)
			{
				revisionBuilder.AddNewObjectState(item, null, knownRooted: true);
			}
			else if (addIfHasObjectGroup)
			{
				revisionBuilder.AddExistingObjectState(item.ObjectPartitionId, item2);
			}
		}
	}

	public void UpdateObjectGroupsFromRevisionBuilder(DataElementGraph graph, DataElementGraph.RevisionBuilder revisionBuilder)
	{
		List<ObjectPartitionId> list = new List<ObjectPartitionId>(ObjectStates.Select((Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> tuple2) => tuple2.Item1.ObjectPartitionId));
		foreach (ObjectPartitionId item2 in list)
		{
			if (revisionBuilder.TryGetObjectGroupForObject(item2, out var objectGroupId))
			{
				DataElementGraph.ObjectGroupNode item = graph.FindDataElementNode<DataElementGraph.ObjectGroupNode>(objectGroupId, DataElementGraph.DeLoadSource.FromDec);
				Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode> tuple = _states[item2.PartitionId];
				_states[item2.PartitionId] = new Tuple<ObjectStateInObjectGroup, DataElementGraph.ObjectGroupNode>(tuple.Item1, item);
			}
		}
	}

	public bool HaveStateForPartition(PartitionId partitionId)
	{
		return _states.ContainsKey(partitionId);
	}
}
