using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Administration.Query;

internal class ListSourceComparer : IComparer<ISource>
{
	private CultureInfo CultureInfo = CultureInfo.CurrentCulture;

	public ListSourceComparer(CultureInfo cultureInfo)
	{
		CultureInfo = cultureInfo;
	}

	public int Compare(ISource s1, ISource s2)
	{
		if (s1 == s2)
		{
			return 0;
		}
		if (s2 == null)
		{
			return 1;
		}
		if (s1 == null)
		{
			return -1;
		}
		int num = string.Compare(s1.Name, s2.Name, CultureInfo, CompareOptions.IgnoreCase);
		if (num != 0)
		{
			return num;
		}
		if (s1.BuiltIn == s2.BuiltIn)
		{
			if (s2.Owner == null)
			{
				return 1;
			}
			if (s1.Owner == null)
			{
				return -1;
			}
			return s1.Owner.Level - s2.Owner.Level;
		}
		if (s2.BuiltIn)
		{
			return -1;
		}
		return 1;
	}
}
