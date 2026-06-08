using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class DataElementGraphOnCollection : DataElementGraph
{
	private readonly DataElementCollection _dataElementCollection;

	private readonly StorageIndex _storageIndex;

	public override ExtendedGuid.Allocator ExtendedGuidAllocator => null;

	public DataElementGraphOnCollection(DataElementCollection dataElementCollection, StorageIndex storageIndex)
		: base(assignStoreSerialNumbers: true)
	{
		_dataElementCollection = dataElementCollection;
		_storageIndex = storageIndex;
	}

	public DataElementGraphOnCollection(DataElementCollection dataElementCollection, DataElementId storageIndexId)
		: this(dataElementCollection, dataElementCollection.GetDataElement<StorageIndex>(storageIndexId))
	{
	}

	protected override ArrayGuid OnGetStoredCellStorageSchemaId()
	{
		if (!_storageIndex.MapKey<StorageManifest>(IndexNodeId.Root, _dataElementCollection, out var dataElement) || dataElement == null)
		{
			return ArrayGuid.Empty;
		}
		return dataElement.SchemaId;
	}

	protected override DataElement OnGetCachedDataElement(DataElementId dataElementId)
	{
		return _dataElementCollection.GetDataElement<DataElement>(dataElementId, nullIfNotFound: true);
	}

	protected override IEnumerable<DataElement> OnCacheDataElements(ImmutableList<DataElementId> dataElementIds)
	{
		return Enumerable.Empty<DataElement>();
	}

	protected override DataElementCollection OnGetDataElementFragments(DataElementId dataElementId, SerialNumberKnowledge serialNumberKnowledge, ulong quota)
	{
		throw new NotImplementedException();
	}

	protected override DataElementInfo OnGetDataElementInfo(DataElementId dataElementId, bool nullIfNotFound)
	{
		DataElement dataElement = _dataElementCollection.GetDataElement<DataElement>(dataElementId, nullIfNotFound);
		if (dataElement == null)
		{
			return null;
		}
		return new DataElementInfo(1, dataElement.Type, dataElement.SerialNumber, dataElement.SerializedSize, dataElement.ComputeCrc32Checksum(), dataElement.DataElementReferences, dataElement.IndexNodeReferences);
	}

	protected override bool OnGetIndexEntry(IndexNodeId indexNodeId, out IndexEntry indexEntry, out int refCount, out int cellRefCount)
	{
		if (!_storageIndex.TryGetEdge(new DataElementGraphNodeId(indexNodeId), BinaryId.Nil, out var edge))
		{
			indexEntry = null;
			refCount = 0;
			cellRefCount = 0;
			return false;
		}
		indexEntry = new IndexEntry(edge, indexNodeId.IndexNodeType);
		refCount = 1;
		cellRefCount = 1;
		return true;
	}

	protected override DataElement OnAddDataElement(DataElement dataElement, bool assignStoreSerialNumbers)
	{
		throw new NotSupportedException();
	}

	protected override SerialNumber OnAllocateIndexSerialNumber()
	{
		throw new NotSupportedException();
	}

	protected override void OnStartUpdateTransaction(StoreUpdateOptions options = null)
	{
		throw new NotSupportedException();
	}

	protected override void OnCommitUpdateTransaction(ICollection<KeyValuePair<Node, bool>> pendingNodes, SerialNumberKnowledge.Builder serialNumberKnowledgeBuilder, ulong clientCurrentWaterline, Knowledge clientCurrentKnowledge, out ulong updatedWaterline, TransactionContext transactionContext, IReadOnlyList<ContentProperty> contentPropertyUpdates)
	{
		throw new NotSupportedException();
	}

	protected override void OnRefresh(bool prefetchTopology)
	{
	}

	public override void GetDataElementIds(out IEnumerable<DataElementId> dataElementIds, out IEnumerable<IndexNodeId> keys)
	{
		dataElementIds = from dataElement in _dataElementCollection
			where !dataElement.IsEphemeral
			select dataElement.Id;
		keys = (IEnumerable<IndexNodeId>)_storageIndex.IndexNodeReferences;
	}
}
