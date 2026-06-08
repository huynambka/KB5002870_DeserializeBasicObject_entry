using System;
using System.Collections.Generic;
using System.Linq;

namespace AbsBlobStore.Migration;

public class MigrationProvisioningPool : IEquatable<MigrationProvisioningPool>
{
	private object _logObject;

	public string Id { get; set; }

	public Dictionary<ProvisionedResourceType, ProvisioningResourcePool> ResourcePools { get; set; }

	internal object LogObject => _logObject ?? (_logObject = new
	{
		Id = Id,
		ResourcePools = ResourcePools.Values.Select((ProvisioningResourcePool rp) => rp.LogObject).ToList()
	});

	public bool Equals(MigrationProvisioningPool other)
	{
		if (other != null && Id == other.Id)
		{
			if (ResourcePools != null || other.ResourcePools != null)
			{
				return ResourcePools.Values.SequenceEqual(other.ResourcePools.Values);
			}
			return true;
		}
		return false;
	}
}
