using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class CompoundResourceCapacityProvider : IResourceCapacityProvider
{
	private IEnumerable<IResourceCapacityProvider> _providers;

	internal CompoundResourceCapacityProvider(params IResourceCapacityProvider[] capacityProviders)
	{
		if (capacityProviders == null || capacityProviders.Length == 0)
		{
			throw new ArgumentException("primaryProviders cannot be null or empty");
		}
		_providers = capacityProviders;
	}

	public double GetCapacity(DateTime intervalStart, DateTime intervalEnd)
	{
		foreach (IResourceCapacityProvider provider in _providers)
		{
			double capacity = provider.GetCapacity(intervalStart, intervalEnd);
			if (capacity != 0.0)
			{
				return capacity;
			}
		}
		return 0.0;
	}
}
