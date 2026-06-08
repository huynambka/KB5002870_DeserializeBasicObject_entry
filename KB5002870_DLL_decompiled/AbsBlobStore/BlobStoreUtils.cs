using System;

namespace AbsBlobStore;

public static class BlobStoreUtils
{
	public static BlobStore CreateBlobStore()
	{
		return CreateBlobStore(Guid.NewGuid(), initRuntimeConfig: false, HostServices.Singleton.GetHostContainers());
	}

	public static BlobStore CreateBlobStore(AbsContainerPoolPair hostContainerPools)
	{
		return CreateBlobStore(Guid.NewGuid(), initRuntimeConfig: false, hostContainerPools);
	}

	public static BlobStore CreateBlobStore(Guid requestId, bool initRuntimeConfig, AbsContainerPoolPair hostContainerPools)
	{
		BlobStore blobStore = new AzureBlobStore(hostContainerPools);
		if (initRuntimeConfig)
		{
			blobStore.RefreshConfig(requestId);
		}
		return blobStore;
	}

	public static BlobStore CreateBlobStoreUsingRuntimeConfig(Guid requestId)
	{
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = HostServices.Singleton.GetAbsRuntimeConfig(requestId, forceRefresh: true);
		if (absRuntimeConfig == null)
		{
			throw new InvalidOperationException("readonlyConfig is null");
		}
		if (absRuntimeConfig.StoragePool == null || absRuntimeConfig.StoragePool.PrimaryPool == null || absRuntimeConfig.StoragePool.DRPool == null)
		{
			throw new InvalidOperationException("storagePool is invalid");
		}
		BlobStore blobStore = new AzureBlobStore(absRuntimeConfig.StoragePool);
		blobStore.RefreshConfig(requestId);
		return blobStore;
	}
}
