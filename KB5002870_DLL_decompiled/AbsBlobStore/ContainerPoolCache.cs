using System;

namespace AbsBlobStore;

public class ContainerPoolCache : AbsConfigCache<AbsContainerPoolConfig>
{
	public ContainerPoolCache(IConfigLocatorPersistentStore<AbsContainerPoolConfig> poolStore)
		: this(poolStore, allowConfigCreationOnFetchFailure: true)
	{
	}

	public ContainerPoolCache(IConfigLocatorPersistentStore<AbsContainerPoolConfig> poolStore, bool allowConfigCreationOnFetchFailure)
		: base(poolStore, allowConfigCreationOnFetchFailure)
	{
	}

	public AbsContainerPool GetContainerPool(string containerName, DateTime month, string drContainerName, Guid requestId)
	{
		return GetAbsConfig(containerName, month, drContainerName, requestId)?.ContainerPool;
	}

	public bool RemoveStoredContainerPool(string containerName, DateTime month)
	{
		return RemoveStoredConfig(containerName, month);
	}
}
