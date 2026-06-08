using System;

namespace AbsBlobStore;

public class RuntimeConfigCache : AbsConfigCache<AbsHostRuntimeReadOnlyConfig>
{
	public RuntimeConfigCache(IConfigLocatorPersistentStore<AbsHostRuntimeReadOnlyConfig> poolStore)
		: this(poolStore, allowConfigCreationOnFetchFailure: true)
	{
	}

	public RuntimeConfigCache(IConfigLocatorPersistentStore<AbsHostRuntimeReadOnlyConfig> poolStore, bool allowConfigCreationOnFetchFailure)
		: base(poolStore, allowConfigCreationOnFetchFailure)
	{
	}

	public AbsHostRuntimeReadOnlyConfig GetRuntimeConfig(string containerName, DateTime month, string drContainerName, Guid requestId)
	{
		return GetAbsConfig(containerName, month, drContainerName, requestId);
	}

	public bool RemoveStoredRuntimeConfig(string containerName, DateTime month)
	{
		return RemoveStoredConfig(containerName, month);
	}
}
