using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.CellStorage;

namespace Cobalt;

public abstract class DataElementGraphStoreFromDataElementsBase : DataElementGraphStore
{
	public struct IndexLoadResult
	{
		public IndexNodeId Key => IndexEntry.IndexNodeId;

		public IndexEntry IndexEntry { get; private set; }

		public int RefCount { get; private set; }

		public IndexLoadResult(IndexEntry indexEntry, int refCount)
		{
			this = default(IndexLoadResult);
			if (refCount < 0)
			{
				throw new ArgumentOutOfRangeException("refCount");
			}
			IndexEntry = indexEntry;
			RefCount = refCount;
		}
	}

	public StoreAsDataElements StoreAsDataElements => new StoreAsDataElements(new DataElementCollection(DataElements), StorageIndex);

	public abstract StorageIndex StorageIndex { get; }

	public abstract DataElementCollection DataElements { get; }

	public abstract IDictionary<DataElementGraphNodeId, int> RefCounts { get; }

	public override DataElementGraphNodeId GetRoot()
	{
		if (!StorageIndex.RootEdge.HasValue)
		{
			return DataElementGraphNodeId.Nil;
		}
		return StorageIndex.RootEdge.Value.TargetNodeId;
	}

	protected override DataElementGraphNode OnLoadNode(DataElementGraphNodeId id)
	{
		if (StorageIndex.ContainsEntriesFor(id))
		{
			if (!RefCounts.TryGetValue(id, out var value))
			{
				value = 0;
			}
			return StorageIndex.GetIndexNodeType(id) switch
			{
				IndexNodeType.CellId => new CellNodeX(id, StorageIndex.GetEdges(id), value), 
				IndexNodeType.RevisionId => new RevisionNode(id, StorageIndex.GetEdges(id), value, 0), 
				IndexNodeType.Generic => new GenericIndexNode(id, StorageIndex.GetEdges(id), value), 
				_ => throw new MissingCodeException(), 
			};
		}
		if (DataElements.TryGetDataElement(id.AsDataElementId, out var dataElement))
		{
			if (!RefCounts.TryGetValue(id, out var value2))
			{
				value2 = 0;
			}
			return dataElement.CreateNode(value2);
		}
		return null;
	}

	public override void RevertLoad(IndexNode node)
	{
		if (StorageIndex.ContainsEntriesFor(node.Id))
		{
			ISortedDictionary<BinaryId, DataElementGraphNodeId> edgesAsDictionary = StorageIndex.GetEdgesAsDictionary(node.Id);
			node.Revert(edgesAsDictionary);
		}
	}

	public override bool ExistsAndConnected(DataElementGraphNodeId id)
	{
		if (id.IsDataElementId && DataElements.Contains(id.AsDataElementId))
		{
			return true;
		}
		if (!id.IsIndexNodeId || !StorageIndex.TryGetEdge(id, BinaryId.Nil, out var _))
		{
			return false;
		}
		if (!RefCounts.TryGetValue(id, out var value))
		{
			value = 0;
		}
		return value > 0;
	}

	public override Knowledge GetStoreKnowledge()
	{
		SerialNumberKnowledge.Builder builder = new SerialNumberKnowledge.Builder();
		builder.AddDataElementSerialNumbers(DataElements);
		return new Knowledge(builder.FinishBuild());
	}

	public override long GetApproxStoreSize()
	{
		return DataElements.Aggregate(0L, (long acc, DataElement x) => checked(acc + (long)x.SerializedSize));
	}

	public override DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null)
	{
		throw new NotSupportedException("Store is read only");
	}
}
