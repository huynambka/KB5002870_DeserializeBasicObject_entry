using System;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.DataElementStorage.GenericStore;

namespace Cobalt.StreamStorage;

public abstract class StorageObjectNode : MultiChildIndexNode, IStorageObject
{
	private readonly WeakReference<DataElementGraphUpdate> _update;

	protected StorageObjectNode(DataElementGraphUpdate update)
		: base(update)
	{
		_update = new WeakReference<DataElementGraphUpdate>(update);
	}

	protected StorageObjectNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(update, id)
	{
		_update = new WeakReference<DataElementGraphUpdate>(update);
	}

	protected StorageObjectNode(DataElementGraphNodeId id, IndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	protected StorageObjectNode(DataElementGraphNodeId id, NewIndexNodeMetadata metadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, metadata, edges)
	{
	}

	protected StorageObjectNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	protected StorageObjectNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount = 0)
		: base(id, edges, refCount)
	{
	}

	protected override DataElementGraphUpdate GetUpdateThrowIfNull()
	{
		if (_update != null && _update.TryGetTarget(out var target))
		{
			return target;
		}
		return base.GetUpdateThrowIfNull();
	}

	protected DataElementGraphNode NodeFromStorageObject(IStorageObject storageObject)
	{
		if (!(storageObject is DataElementGraphNode dataElementGraphNode) || (dataElementGraphNode.TheGraph != null && !object.ReferenceEquals(base.TheGraph, dataElementGraphNode.TheGraph)))
		{
			throw new InvalidOperationException("value is not compatible with this store");
		}
		if (!(dataElementGraphNode is StorageObjectNode))
		{
			throw new InvalidOperationException("value is not compatible with this store");
		}
		return dataElementGraphNode;
	}
}
