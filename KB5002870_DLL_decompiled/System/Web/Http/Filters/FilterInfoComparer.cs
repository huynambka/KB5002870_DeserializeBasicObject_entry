using System.Collections.Generic;

namespace System.Web.Http.Filters;

internal sealed class FilterInfoComparer : IComparer<FilterInfo>
{
	private static readonly FilterInfoComparer _instance = new FilterInfoComparer();

	public static FilterInfoComparer Instance => _instance;

	public int Compare(FilterInfo x, FilterInfo y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (x == null)
		{
			return -1;
		}
		if (y == null)
		{
			return 1;
		}
		return x.Scope - y.Scope;
	}
}
