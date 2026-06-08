using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

internal class DefaultSettingComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is Setting && obj2 is Setting)
		{
			return string.Compare(((Setting)obj1).Key, ((Setting)obj2).Key, StringComparison.Ordinal);
		}
		throw new ArgumentException(ClientResources.GetString("ParameterMustBeTypeSetting"));
	}
}
