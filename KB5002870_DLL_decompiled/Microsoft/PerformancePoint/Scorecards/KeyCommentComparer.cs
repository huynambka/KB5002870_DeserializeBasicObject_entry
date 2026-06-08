using System;
using System.Collections;

namespace Microsoft.PerformancePoint.Scorecards;

internal class KeyCommentComparer : IComparer
{
	public int Compare(object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return 0;
		}
		if (obj1 is Comment && obj2 is Comment)
		{
			return string.Compare(((Comment)obj1).Guid.ToString(), ((Comment)obj2).Guid.ToString(), StringComparison.Ordinal);
		}
		throw new ArgumentException(Helper.GetString("ParameterMustBeTypeComment", Helper.GetCurrentUICulture()));
	}
}
