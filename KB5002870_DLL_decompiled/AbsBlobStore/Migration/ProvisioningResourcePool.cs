using System;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore.Migration;

public class ProvisioningResourcePool : IEquatable<ProvisioningResourcePool>
{
	private object _logObject;

	public ProvisionedResourceType ResourceType { get; private set; }

	public IList<ProvisioningSASContainerPair> ContainerPairs { get; private set; }

	internal IList<BlobStorageAccountGroup> StorageAccountGroups { get; private set; }

	internal object LogObject => _logObject ?? (_logObject = new
	{
		ResourceType = ResourceType.ToString(),
		ContainerPairs = ContainerPairs.Select((ProvisioningSASContainerPair cp) => cp.LogObject).ToList()
	});

	public ProvisioningResourcePool(ProvisionedResourceType resourceType, IList<ProvisioningSASContainerPair> containerPairs)
	{
		ResourceType = resourceType;
		ContainerPairs = containerPairs;
		StorageAccountGroups = ContainerPairs.Select((ProvisioningSASContainerPair cp) => new BlobStorageAccountGroup
		{
			StorageAccounts = new List<string> { cp.Primary.ProvAccountName }
		}).ToList();
	}

	public bool Equals(ProvisioningResourcePool other)
	{
		if (other != null && ResourceType == other.ResourceType)
		{
			if (ContainerPairs != null || other.ContainerPairs != null)
			{
				return ContainerPairs.SequenceEqual(other.ContainerPairs);
			}
			return true;
		}
		return false;
	}
}
