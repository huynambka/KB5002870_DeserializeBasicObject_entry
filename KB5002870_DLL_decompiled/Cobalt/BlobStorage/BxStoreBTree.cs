using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class BxStoreBTree : BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>, IWriteableBxIndex, IReadOnlyBxIndex, ISortedDictionary<BinaryId, BxStore.IndexValueAndBsn>, IDictionary<BinaryId, BxStore.IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable
{
	public class BTreeIndexUpdate : BTreeUpdate
	{
		private IndexRoot.Builder _indexRootBuilder;

		private readonly uint _firstNewNodeIdForThisUpdate;

		public BxStoreBTree BxStoreBTree { get; private set; }

		internal BlobStore.Update BlobStoreUpdate { get; private set; }

		public BTreeIndexUpdate(BxStoreBTree bxStoreBTree, BlobStore.Update blobStoreUpdate)
			: base((BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>)bxStoreBTree)
		{
			BxStoreBTree = bxStoreBTree;
			BlobStoreUpdate = blobStoreUpdate;
			_indexRootBuilder = new IndexRoot.Builder(bxStoreBTree._indexRoot);
			_firstNewNodeIdForThisUpdate = _indexRootBuilder.NextNodeIdToAllocate;
		}

		protected override void OnPerformCommit(uint newRoot, IList<Tuple<uint, Atom, NodeType>> newOrUpdatedNodes, IList<uint> deletedNodes)
		{
			using (ComponentTracer.Create(ComponentId.BxBtree, Log.Level.Verbose, "OnPerformCommit", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 1075))
			{
				foreach (Tuple<uint, Atom, NodeType> newOrUpdatedNode in newOrUpdatedNodes)
				{
					uint item = newOrUpdatedNode.Item1;
					Atom item2 = newOrUpdatedNode.Item2;
					NodeType item3 = newOrUpdatedNode.Item3;
					ulong storageToken = 0uL;
					BxStoreBTree._indexRoot.TryGetStorageToken(item, out storageToken);
					BlobStoreUpdate.PutBlob(BxStoreBTree._indexRoot.GetBlobIdForIndexNode(item), item2, new BlobStore.BlobProperties((byte)((item3 == NodeType.Leaf) ? 3 : 4)), storageToken, 0uL);
					if (storageToken != 0)
					{
						MetricCollector.NumericIncrement("BxStore.BTreeNodesUpdated");
						MetricCollector.NumericAdd("BxStore.BTreeNodesBytesUpdated", item2.Length);
					}
					else
					{
						MetricCollector.NumericIncrement("BxStore.BTreeNodesAdded");
						MetricCollector.NumericAdd("BxStore.BTreeNodesBytesAdded", item2.Length);
					}
				}
				BlobStoreUpdate.DeleteBlobs(from x in deletedNodes
					where x < _firstNewNodeIdForThisUpdate
					select BxStoreBTree._indexRoot.GetBlobIdAndStorageToken(x));
				MetricCollector.NumericAdd("BxStore.BTreeNodesDeleted", deletedNodes.Count);
				if (newRoot != 0)
				{
					_indexRootBuilder.RootNodeId = newRoot;
				}
			}
		}

		public override uint AllocateNodeId()
		{
			return _indexRootBuilder.AllocateNodeId();
		}

		public void Finish(BlobStore.Update.FinalizeUpdateResults finalizeUpdateResults)
		{
			using (ComponentTracer.Create(ComponentId.BxBtree, Log.Level.Verbose, "Finish", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 1132))
			{
				IndexRoot indexRoot = _indexRootBuilder.FinishBuild(finalizeUpdateResults);
				indexRoot.PutToBlob(BlobStoreUpdate);
				MetricCollector.NumericIncrement("BxStore.BTreeNodeRootWrites");
				_indexRootBuilder = null;
			}
		}
	}

	private class KeyComparerImpl : Comparer<BinaryId>
	{
		public override int Compare(BinaryId x, BinaryId y)
		{
			return x.CompareTo(y);
		}
	}

	public static readonly Comparer<BinaryId> KeyComparer = new KeyComparerImpl();

	private readonly BlobStore _store;

	private readonly IndexRoot _indexRoot;

	protected override uint RootNodeId => _indexRoot.RootNodeId;

	public static void LoadCreateIfNotExist(BPlusTreeConfig bTreeConfig, BlobStore store, BlobStore.Update blobStoreUpdate, BinaryId indexId, bool createIfNotExist, out BxStoreBTree index, out BTreeIndexUpdate update)
	{
		using (ComponentTracer.Create(ComponentId.BxBtree, new VerbosityMessage(Log.Level.Verbose, "BxStoreBTree loading IndexRoot for IndexId={0}", (indexId == BxStoreOnBlobStore.BlobCollectionIndexId) ? "BlobCollectionIndex" : indexId.ToString()), "LoadCreateIfNotExist", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 836))
		{
			BlobStore.BlobQuery blobQuery = new BlobStore.BlobQuery();
			blobQuery.BlobId = IndexRoot.GetIndexRootBlobId(indexId);
			blobQuery.StorageToken = 0uL;
			BlobStore.BlobQuery blobQuery2 = blobQuery;
			store.Reader.ExecuteQuery(blobQuery2);
			IndexRoot indexRoot;
			if (blobQuery2.QueriedBlob == null)
			{
				MetricCollector.NumericIncrement("BxStore.BTreeNodeRootReadsNotFound");
				if (createIfNotExist)
				{
					indexRoot = new IndexRoot(indexId, bTreeConfig.BranchingFactor);
					index = new BxStoreBTree(store, indexRoot, bTreeConfig);
					update = index.CreateUpdateTransaction(blobStoreUpdate);
				}
				else
				{
					index = null;
					update = null;
				}
				return;
			}
			if (IndexRoot.IsIndexRoot(blobQuery2.QueriedBlob.Data))
			{
				MetricCollector.NumericIncrement("BxStore.BTreeNodeRootReads");
				indexRoot = new IndexRoot(indexId, blobQuery2.QueriedBlob);
				index = new BxStoreBTree(store, indexRoot, bTreeConfig);
				update = index.CreateUpdateTransaction(blobStoreUpdate);
				return;
			}
			MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
			MetricCollector.NumericAdd("BxStore.ReadIndexBlobBytes", blobQuery2.QueriedBlob.Data.Length);
			indexRoot = new IndexRoot(indexId, bTreeConfig.BranchingFactor);
			index = new BxStoreBTree(store, indexRoot, bTreeConfig);
			update = index.CreateUpdateTransaction(blobStoreUpdate);
			FlatIndex flatIndex = new FlatIndex(blobQuery2.QueriedBlob.Data);
			foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item in flatIndex)
			{
				index.Add(item);
			}
		}
	}

	public static void Delete(BlobStore store, BlobStore.Update blobStoreUpdate, BinaryId indexId)
	{
		BlobStore.BlobQuery blobQuery = new BlobStore.BlobQuery();
		blobQuery.BlobId = IndexRoot.GetIndexRootBlobId(indexId);
		blobQuery.StorageToken = 0uL;
		BlobStore.BlobQuery blobQuery2 = blobQuery;
		store.Reader.ExecuteQuery(blobQuery2);
		if (blobQuery2.QueriedBlob != null)
		{
			if (IndexRoot.IsIndexRoot(blobQuery2.QueriedBlob.Data))
			{
				IndexRoot indexRoot = new IndexRoot(indexId, blobQuery2.QueriedBlob);
				indexRoot.DeleteAllIndexBlobs(blobStoreUpdate);
			}
			else
			{
				blobStoreUpdate.DeleteBlob(IndexRoot.GetIndexRootBlobId(indexId), 0uL);
			}
		}
	}

	public BxStoreBTree(BlobStore store, IndexRoot indexRoot, BPlusTreeConfig config)
		: base(config, KeyComparer, BinaryId.ToLegacyByteArrayBinarySerializer, (IBinarySerializer<BxStore.IndexValueAndBsn>)null)
	{
		_store = store;
		_indexRoot = indexRoot;
	}

	public override BTreeUpdate CreateUpdateTransaction()
	{
		throw new NotSupportedException("Use other overload");
	}

	public BTreeIndexUpdate CreateUpdateTransaction(BlobStore.Update blobStoreUpdate)
	{
		return new BTreeIndexUpdate(this, blobStoreUpdate);
	}

	protected override Atom Load(uint id)
	{
		using (ComponentTracer.Create(ComponentId.BxBtree, new VerbosityMessage(Log.Level.Verbose, "Loading node {0}", id), "Load", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 969))
		{
			if (!_indexRoot.TryGetStorageToken(id, out var storageToken))
			{
				MetricCollector.NumericIncrement("BxStore.BTreeNodeReads");
				return null;
			}
			BlobStore.BlobQuery blobQuery = new BlobStore.BlobQuery();
			blobQuery.BlobId = new BlobStore.BlobId(_indexRoot.IndexId, id);
			blobQuery.StorageToken = storageToken;
			BlobStore.BlobQuery blobQuery2 = blobQuery;
			_store.Reader.ExecuteQuery(blobQuery2);
			if (blobQuery2.QueriedBlob == null)
			{
				throw new ErrorExceptionTag(23938339u, ErrorValue.BxStoreBTreeNodeMissing);
			}
			MetricCollector.NumericIncrement("BxStore.BTreeNodeReads");
			return blobQuery2.QueriedBlob.Data;
		}
	}

	protected override bool ExistsAndConnected(uint id)
	{
		using (ComponentTracer.Create(ComponentId.BxBtree, Log.Level.Verbose, "ExistsAndConnected", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 996))
		{
			return Load(id) != null;
		}
	}

	public ulong AllocateBsn()
	{
		BTreeUpdate updateThrowIfNull = GetUpdateThrowIfNull();
		if (!(updateThrowIfNull is BTreeIndexUpdate bTreeIndexUpdate))
		{
			throw new ShipAssertFailedException();
		}
		return bTreeIndexUpdate.BlobStoreUpdate.AllocateBsn();
	}

	public IList<BxStore.IndexEntry> QueryChanges(ulong bsn)
	{
		BlobStore.BlobQuery[] array = _indexRoot.NodeIds.Select((KeyValuePair<uint, ulong> x) => new BlobStore.BlobQuery
		{
			BlobId = _indexRoot.GetBlobIdForIndexNode(x.Key),
			StorageToken = x.Value
		}).ToArray();
		_store.Reader.ExecuteQuery(array);
		MetricCollector.NumericAdd("BxStore.BTreeNodeReads", array.Length);
		List<BxStore.IndexEntry> list = new List<BxStore.IndexEntry>();
		BlobStore.BlobQuery[] array2 = array;
		foreach (BlobStore.BlobQuery blobQuery in array2)
		{
			MetricCollector.NumericAdd("BxStore.ChangeQueriedIndexBytes", blobQuery.QueriedBlob.Data.Length);
			foreach (KeyValuePair<BinaryId, BxStore.IndexValueAndBsn> item in BPlusTree<BinaryId, BxStore.IndexValueAndBsn, uint>.LeafKeyValuePairs(blobQuery.QueriedBlob.Data, BinaryId.ToLegacyByteArrayBinarySerializer, null))
			{
				if (item.Value.Bsn > bsn)
				{
					list.Add(new BxStore.IndexEntry(item.Key, item.Value.Value, item.Value.Bsn));
					MetricCollector.NumericIncrement("BxStore.ChangeQueriedIndexEntries");
				}
			}
		}
		return list;
	}
}
