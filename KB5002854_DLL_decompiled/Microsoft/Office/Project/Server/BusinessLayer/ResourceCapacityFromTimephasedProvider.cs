using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceCapacityFromTimephasedProvider : IResourceCapacityProvider
{
	private IDictionary<DateTime, IResourceCapacityInterval> _capacityByDate;

	internal ResourceCapacityFromTimephasedProvider(IEnumerable<IResourceCapacityInterval> capacityData)
	{
		if (capacityData == null)
		{
			throw new ArgumentNullException("capacityData");
		}
		_capacityByDate = capacityData.Distinct((IResourceCapacityInterval cap) => cap.IntervalStart).ToDictionary((IResourceCapacityInterval cap) => cap.IntervalStart);
	}

	public double GetCapacity(DateTime intervalStart, DateTime intervalEnd)
	{
		if (_capacityByDate.TryGetValue(intervalStart, out var value))
		{
			if (value.IntervalEnd != intervalEnd)
			{
				throw new InvalidOperationException("The date provided for intervalEnd does not correspond to the same interval as intervalStart or is outside the data contained in the provider");
			}
			return value.Capacity;
		}
		return 0.0;
	}
}
