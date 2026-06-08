using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

internal class DefaultDiffComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is Diff && obj2 is Diff)
		{
			return string.Compare(((Diff)obj1).FieldChanged, ((Diff)obj2).FieldChanged, StringComparison.Ordinal);
		}
		throw new ArgumentException(Helper.GetString("ParameterMustBeTypeDiff", Helper.GetCurrentUICulture()));
	}
}
