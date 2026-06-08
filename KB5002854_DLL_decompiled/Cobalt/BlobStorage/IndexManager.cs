using Cobalt.Base;
using Cobalt.PerformanceTracing;

namespace Cobalt.BlobStorage;

public static class IndexManager
{
	public enum KnownIndexType
	{
		Unknown,
		BlobCollectionIndex,
		StorageIndex,
		ContentPropertiesIndex
	}

	public static IWriteableBxIndex LoadIndex(BPlusTreeConfig bTreeConfig, BlobStore store, BinaryId indexId, bool okIfNotExist)
	{
		using (ComponentTracer.Create(ComponentId.BxBtree, new VerbosityMessage(Log.Level.Verbose, "Loading IndexId:{0}", GetReadableIndexId(indexId)), "LoadIndex", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreIndex.cs", 40))
		{
			BlobStore.BlobQuery blobQuery = new BlobStore.BlobQuery();
			blobQuery.BlobId = IndexRoot.GetIndexRootBlobId(indexId);
			blobQuery.StorageToken = 0uL;
			BlobStore.BlobQuery blobQuery2 = blobQuery;
			store.Reader.ExecuteQuery(blobQuery2);
			if (blobQuery2.QueriedBlob == null)
			{
				IndexRoot indexRoot = new IndexRoot(indexId, bTreeConfig.BranchingFactor);
				Log.WriteTag(23938331u, ComponentId.BxStore, Log.Level.Verbose, "No index found, defaulting to a new B-Tree with a branching factor of {0}", bTreeConfig.BranchingFactor);
				MetricCollector.NumericIncrement("BxStore.BTreeNodeRootReadsNotFound");
				return new BxStoreBTree(store, indexRoot, bTreeConfig);
			}
			if (IndexRoot.IsIndexRoot(blobQuery2.QueriedBlob.Data))
			{
				IndexRoot indexRoot = new IndexRoot(indexId, blobQuery2.QueriedBlob);
				MetricCollector.NumericIncrement("BxStore.BTreeNodeRootReads");
				Log.WriteTag(23938332u, ComponentId.BxStore, Log.Level.Verbose, "Found B-Tree index. BranchingFactor:{0}, Node Count:{1}", indexRoot.BranchingFactor, indexRoot.CountOfNodes);
				return new BxStoreBTree(store, indexRoot, bTreeConfig);
			}
			FlatIndex flatIndex = new FlatIndex(blobQuery2.QueriedBlob.Data);
			MetricCollector.NumericIncrement("BxStore.ReadIndexBlobs");
			MetricCollector.NumericAdd("BxStore.ReadIndexBlobBytes", blobQuery2.QueriedBlob.Data.Length);
			Log.WriteTag(23938333u, ComponentId.BxStore, Log.Level.Verbose, "Found flat index. Entry Count:{0}", flatIndex.Count);
			return flatIndex;
		}
	}

	public static KnownIndexType GetKnownIndexType(BinaryId indexId)
	{
		if (indexId == BxStoreOnBlobStoreNew.BlobCollectionIndexId)
		{
			return KnownIndexType.BlobCollectionIndex;
		}
		if (indexId == DataElementGraphOnStore.StorageIndexId)
		{
			return KnownIndexType.StorageIndex;
		}
		if (indexId == DataElementGraphOnStore.ContentPropertiesIndexId)
		{
			return KnownIndexType.ContentPropertiesIndex;
		}
		return KnownIndexType.Unknown;
	}

	public static string GetReadableIndexId(BinaryId indexId)
	{
		return GetKnownIndexType(indexId) switch
		{
			KnownIndexType.BlobCollectionIndex => "BlobCollectionIndex", 
			KnownIndexType.StorageIndex => "StorageIndex", 
			KnownIndexType.ContentPropertiesIndex => "ContentProperties", 
			_ => indexId.ToString(), 
		};
	}
}
