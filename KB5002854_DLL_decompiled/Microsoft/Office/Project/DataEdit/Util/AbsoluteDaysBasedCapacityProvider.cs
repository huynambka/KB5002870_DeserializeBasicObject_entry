using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal class AbsoluteDaysBasedCapacityProvider : IResourceCapacityProvider
{
	private long _defaultCapacityPerDay;

	internal AbsoluteDaysBasedCapacityProvider(long defaultCapacityPerDay)
	{
		_defaultCapacityPerDay = defaultCapacityPerDay;
	}

	public double GetCapacity(DateTime start, DateTime end)
	{
		TimeSpan timeSpan = end.Date - start.Date;
		if (end.TimeOfDay.Ticks > 0)
		{
			timeSpan = timeSpan.Add(TimeSpan.FromDays(1.0));
		}
		return Convert.ToDouble(timeSpan.Days * _defaultCapacityPerDay);
	}
}
