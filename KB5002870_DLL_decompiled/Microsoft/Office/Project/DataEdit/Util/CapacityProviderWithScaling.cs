using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class CapacityProviderWithScaling : IResourceCapacityProvider
{
	private IResourceCapacityProvider _provider;

	private double _scalar;

	internal CapacityProviderWithScaling(IResourceCapacityProvider capacityProvider, double capacityScalar)
	{
		_provider = capacityProvider;
		_scalar = capacityScalar;
	}

	public double GetCapacity(DateTime intervalStart, DateTime intervalEnd)
	{
		return _provider.GetCapacity(intervalStart, intervalEnd) * _scalar;
	}
}
