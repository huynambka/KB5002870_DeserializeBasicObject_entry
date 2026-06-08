using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

internal class DefaultBpmPropertyComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is BpmProperty && obj2 is BpmProperty)
		{
			return string.Compare(((BpmProperty)obj1).DisplayName, ((BpmProperty)obj2).DisplayName, StringComparison.Ordinal);
		}
		throw new ArgumentException(ClientResources.GetString("ParameterType_BpmProperty"));
	}
}
