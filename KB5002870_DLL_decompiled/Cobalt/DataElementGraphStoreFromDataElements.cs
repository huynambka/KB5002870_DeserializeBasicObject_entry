using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class DataElementGraphStoreFromDataElements : DataElementGraphStoreFromDataElementsBase
{
	private class UpdateImpl : DataElementGraphStoreUpdate
	{
		private readonly DataElementGraphStoreFromDataElements _store;

		public override ExtendedGuid.Allocator GuidAllocator => _store.Allocator;

		public override BlackBoxWriter BlackBoxWriter => BlackBoxWriter.Nil;

		public UpdateImpl(DataElementGraphStoreFromDataElements store)
			: base(store)
		{
			_store = store;
		}

		public override ISortedDictionary<BinaryId, DataElementGraphNodeId> GetWriteableIndexForNode(DataElementGraphNodeId id, bool useSharedIndex)
		{
			return _store.StorageIndex.GetEdges(id).GetSortedDictionary();
		}

		protected override void OnCommit(DataElementGraphNew graph, object commitArgs, RootUpdate rootUpdate, IEnumerable<NodeCommitInfo> nodeCommitInfos)
		{
			using (new PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.PushLoadScope(graph))
			{
				HashSet<DataElementGraphNodeId> hashSet = new HashSet<DataElementGraphNodeId>();
				StorageIndex.Builder builder = new StorageIndex.Builder();
				DataElementCollection dataElementCollection = new DataElementCollection();
				foreach (NodeCommitInfo nodeCommitInfo in nodeCommitInfos)
				{
					DataElementGraphNode node = nodeCommitInfo.Node;
					int previousRefCount = nodeCommitInfo.PreviousRefCount;
					hashSet.Add(node.Id);
					if (node is DataElementNode)
					{
						DataElementNode dataElementNode = (DataElementNode)node;
						if (previousRefCount == 0)
						{
							dataElementNode.SerialNumber = SerialNumber.New();
							dataElementCollection.Add(dataElementNode.GetDataElement());
						}
						_store._refCounts[dataElementNode.Id] = node.RefCount;
						continue;
					}
					if (node is IndexNode)
					{
						IndexNode indexNode = (IndexNode)node;
						if (indexNode.RefCount > 0)
						{
							indexNode.SerialNumber = SerialNumber.New();
							builder.AddEntries(indexNode.IndexEntries);
						}
						_store._refCounts[indexNode.Id] = node.RefCount;
						continue;
					}
					throw new MissingCodeException();
				}
				foreach (DataElement dataElement in _store.DataElements)
				{
					if (!hashSet.Contains(dataElement.DataElementGraphNodeId))
					{
						if (!_store._refCounts.TryGetValue(dataElement.DataElementGraphNodeId, out var value))
						{
							throw new CatastrophicBugException("_refCounts entries must exist for all data elements");
						}
						if (value > 0)
						{
							dataElementCollection.Add(dataElement);
						}
					}
				}
				foreach (IndexEntry indexEntry in _store.StorageIndex.IndexEntries)
				{
					if (!indexEntry.Edge.IsRoot && !hashSet.Contains(indexEntry.Edge.SourceNodeId))
					{
						if (!_store._refCounts.TryGetValue(indexEntry.Edge.SourceNodeId, out var value2))
						{
							throw new CatastrophicBugException("_indexEntryRefCounts entries must exist for all index entries in the storage index");
						}
						if (value2 > 0 && !builder.ContainsEdge(indexEntry.Edge.SourceNodeId, indexEntry.Edge.EdgeId))
						{
							builder.AddEntry(indexEntry);
						}
					}
				}
				KeyValuePair<DataElementGraphNodeId, int>[] array = _store._refCounts.Where((KeyValuePair<DataElementGraphNodeId, int> x) => x.Value == 0).ToArray();
				foreach (KeyValuePair<DataElementGraphNodeId, int> keyValuePair in array)
				{
					_store._refCounts.Remove(keyValuePair.Key);
				}
				if (rootUpdate.RootUpdated)
				{
					builder.AddEntry(new IndexEntry(new DataElementGraphNodeId(IndexNodeId.Root), BinaryId.Nil, rootUpdate.UpdatedRootId, IndexNodeType.Root));
				}
				_store._storageIndex = builder.FinishBuild();
				_store._dataElements = dataElementCollection;
			}
		}
	}

	private StorageIndex _storageIndex;

	private DataElementCollection _dataElements;

	private readonly Dictionary<DataElementGraphNodeId, int> _refCounts;

	public override StorageIndex StorageIndex => _storageIndex;

	public override DataElementCollection DataElements => _dataElements;

	public override IDictionary<DataElementGraphNodeId, int> RefCounts => _refCounts;

	private ExtendedGuid.Allocator Allocator { get; set; }

	public DataElementGraphStoreFromDataElements()
		: this(new DataElementCollection(), StorageIndex.Empty)
	{
	}

	public DataElementGraphStoreFromDataElements(StoreAsDataElements storeAsDataElements)
		: this(storeAsDataElements.DataElements, storeAsDataElements.StorageIndex)
	{
	}

	public DataElementGraphStoreFromDataElements(DataElementCollection dataElements, StorageIndex storageIndex)
	{
		Allocator = new ExtendedGuid.Allocator(synchronize: false);
		_dataElements = dataElements;
		_storageIndex = storageIndex;
		_refCounts = DataElementReferenceGraph.CalculateRefCounts(dataElements, storageIndex);
	}

	public DataElementGraphStoreFromDataElements(IEnumerable<DataElement> dataElements, StorageIndex storageIndex)
		: this(new DataElementCollection(dataElements), storageIndex)
	{
	}

	public override DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null)
	{
		return new UpdateImpl(this);
	}
}
