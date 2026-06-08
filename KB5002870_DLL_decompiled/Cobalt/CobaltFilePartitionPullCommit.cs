using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.BlobStorage;

namespace Cobalt;

public class CobaltFilePartitionPullCommit : CobaltFilePartition
{
	private HostBlobStorePullCommit _hostBlobStore;

	public override HostBlobStore BaseHostBlobStore
	{
		get
		{
			if (!base.Configured)
			{
				throw new InvalidOperationException("CobaltFilePartitionPullCommit hasn't been configured.");
			}
			return _hostBlobStore.BaseHostBlobStore;
		}
	}

	public CobaltFilePartitionPullCommit(bool deferredAccess, DisposalEscrow disposal)
		: base(deferredAccess, disposal)
	{
	}

	public override void Configure(FilePartitionId? partitionId, HostBlobStore hostBlobStore, BlobStore mrtStore, Schema schema, bool newFile, bool? cellSchemaIsGenericFdaHint = null, CellStorageConfig cellStorageConfig = null, FileDataExclusion fileDataExclusion = FileDataExclusion.NoExclusion, DataHashingMetrics hashingMetrics = null, HostMetadataStore metadataStore = null, StreamStorageConfig streamStorageConfig = null)
	{
		_hostBlobStore = new HostBlobStorePullCommit(hostBlobStore);
		base.Configure(partitionId, _hostBlobStore, mrtStore, schema, newFile, cellSchemaIsGenericFdaHint, cellStorageConfig, fileDataExclusion, hashingMetrics, metadataStore, streamStorageConfig);
	}

	public void CommitChanges(out List<HostBlobStore.Blob> putBlobs, out List<ulong> deleteBlobs, out List<ulong> commitMultiSessionUpdateBlobs, out bool deleteAllExistingState, out TransactionContext transactionContext, out IHostBlobStoreIdAllocator idAllocator)
	{
		if (Zombied)
		{
			throw new InvalidOperationException("Object has been zombied");
		}
		base.CommitChanges();
		HostBlobStorePullCommit.CommitResults results = _hostBlobStore.GetResults();
		putBlobs = results.PutBlobs;
		deleteBlobs = results.DeleteBlobs;
		commitMultiSessionUpdateBlobs = results.CommitMultiSessionUpdateBlobs;
		deleteAllExistingState = results.DeleteAllExistingState;
		transactionContext = results.StoreUpdateOptions.TransactionContext;
		idAllocator = results.IdAllocator;
	}

	public StoreUpdateOptions GetStoreUpdateOptions()
	{
		return _hostBlobStore.GetUpdateOptions();
	}

	public override void CommitChanges()
	{
		throw new InvalidOperationException("This method is not supported on CobaltFilePartitionPullCommit. Use the other overload.");
	}

	public override void Zombie()
	{
		base.Zombie();
		_hostBlobStore = null;
	}
}
