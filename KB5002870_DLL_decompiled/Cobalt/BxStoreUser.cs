using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class BxStoreUser
{
	public enum StoreSchema
	{
		Nil,
		CellStorage,
		StreamGraph
	}

	protected abstract FileType StoreFileType { get; }

	protected abstract string StoreFilename { get; }

	protected void GetBxStore(FilePartitionId partitionId, TransactionContext transactionContext, bool nullIfPartitionNotSupported, out BxStore bxStore, out StoreSchemaDetails storeSchemaDetails)
	{
		OnBxStoreOperation();
		bxStore = GetBxStore(partitionId, nullIfPartitionNotSupported);
		if (bxStore == null)
		{
			bxStore = null;
			storeSchemaDetails = null;
			return;
		}
		storeSchemaDetails = StoreSchemaDetails.Get(bxStore, transactionContext, partitionId, StoreFileType, StoreFilename);
		if (storeSchemaDetails.ShouldEmptyOverride)
		{
			bxStore = GetEmptyOverrideBxStore(partitionId, nullIfPartitionNotSupported);
		}
	}

	protected abstract BxStore GetBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported);

	protected abstract BxStore GetEmptyOverrideBxStore(FilePartitionId partitionId, bool nullIfPartitionNotSupported);

	protected virtual void OnBxStoreOperation()
	{
	}

	internal static CellStorageConfig GetCellStorageConfig(HostBlobStore hostBlobStore, FilePartitionId partitionId)
	{
		ArrayGuid arrayGuid = ((hostBlobStore.UniqueId != ArrayGuid.Empty) ? hostBlobStore.UniqueId : ArrayGuid.NewGuid());
		CellStorageConfig cellStorageConfig = new CellStorageConfig();
		cellStorageConfig.StoreFragmentSize = 1048576uL;
		cellStorageConfig.WaterlineGuid = arrayGuid.NotGuid();
		cellStorageConfig.AllocateHashes = null;
		cellStorageConfig.UseWaterlineGuidForSerialNumberKnowledge = partitionId != FilePartitionId.O14EditorsTable && partitionId != FilePartitionId.Content;
		return cellStorageConfig;
	}
}
