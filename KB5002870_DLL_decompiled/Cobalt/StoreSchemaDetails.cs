using Cobalt.Base.Collections;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.StreamStorage;

namespace Cobalt;

public class StoreSchemaDetails
{
	public StoreSchema StoreSchema { get; private set; }

	public bool ShouldUseStreamGraph { get; private set; }

	public bool ShouldEmptyOverride { get; private set; }

	public static StoreSchemaDetails Get(BxStore bxStore, TransactionContext transactionContext, FilePartitionId partitionId, FileType fileType, string filename)
	{
		using (ComponentTracer.Create(ComponentId.StreamGraphStore, Log.Level.Verbose, "Get", "d:\\dbs\\el\\zlt\\dev\\cobalt\\CobaltCore\\BlobStorage\\BxStoreUser.cs", 29))
		{
			BxStore.IndexQuery indexQuery = new BxStore.IndexQuery();
			indexQuery.IndexId = StreamGraphStoreInBlobs.VersionIndexId;
			indexQuery.Key = StreamGraphStoreInBlobs.VersionKey;
			BxStore.IndexQuery indexQuery2 = indexQuery;
			bxStore.Reader.ExecuteQuery(indexQuery2.AsEnumerable(), transactionContext);
			StoreSchema storeSchema;
			if (indexQuery2.Entry == null)
			{
				BxStore.BlobCollectionQuery blobCollectionQuery = new BxStore.BlobCollectionQuery();
				blobCollectionQuery.BlobCollectionId = DataElementGraphOnStore.MasterBlobId;
				BxStore.BlobCollectionQuery blobCollectionQuery2 = blobCollectionQuery;
				bxStore.Reader.ExecuteQuery(blobCollectionQuery2.AsEnumerable(), transactionContext);
				if (blobCollectionQuery2.QueriedBlobCollection != null)
				{
					DataElementGraphOnStore.MasterInfo masterInfo = DataElementGraphOnStore.MasterInfo.FromBlob(blobCollectionQuery2.QueriedBlobCollection);
					storeSchema = ((masterInfo.CachedCellSchemaId == CellStorageUsageConstants.GenericFdaSchemaId) ? StoreSchema.GenericFda : ((!masterInfo.CachedCellSchemaId.IsEmpty) ? StoreSchema.PackagingFda : StoreSchema.Empty));
				}
				else
				{
					storeSchema = StoreSchema.Empty;
				}
			}
			else
			{
				StreamStorageConfigElement streamStorageConfigElement = CobaltSerializable.Deserialize<StreamStorageConfigElement>(indexQuery2.Entry.Value.ValueData);
				storeSchema = ((streamStorageConfigElement.Version == 2) ? StoreSchema.CurrentStreamGraph : StoreSchema.OldStreamGraph);
			}
			bool shouldUseStreamGraph;
			bool shouldEmptyOverride;
			if (partitionId == FilePartitionId.Content)
			{
				shouldUseStreamGraph = false;
				shouldEmptyOverride = false;
			}
			else if (partitionId == FilePartitionId.DurableMetadata)
			{
				shouldUseStreamGraph = true;
				shouldEmptyOverride = false;
			}
			else
			{
				if (!(partitionId == FilePartitionId.Preview))
				{
					throw new MissingCodeException();
				}
				shouldUseStreamGraph = true;
				shouldEmptyOverride = storeSchema != StoreSchema.Empty && storeSchema != StoreSchema.CurrentStreamGraph;
				storeSchema = StoreSchema.CurrentStreamGraph;
			}
			return new StoreSchemaDetails(storeSchema, shouldUseStreamGraph, shouldEmptyOverride);
		}
	}

	private StoreSchemaDetails(StoreSchema storeSchema, bool shouldUseStreamGraph, bool shouldEmptyOverride)
	{
		StoreSchema = storeSchema;
		ShouldUseStreamGraph = shouldUseStreamGraph;
		ShouldEmptyOverride = shouldEmptyOverride;
	}
}
