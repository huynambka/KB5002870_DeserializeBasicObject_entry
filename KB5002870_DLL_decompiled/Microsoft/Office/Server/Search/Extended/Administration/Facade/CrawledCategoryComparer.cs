using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class CrawledCategoryComparer : IComparer<CrawledCategory>
{
	private List<ExtendedSearchSort> lstComparer;

	internal CrawledCategoryComparer(List<ExtendedSearchSort> lstComp)
	{
		lstComparer = lstComp;
	}

	public int Compare(CrawledCategory x, CrawledCategory y)
	{
		int num = 0;
		if (lstComparer.Count == 0)
		{
			return num;
		}
		foreach (ExtendedSearchSort item in lstComparer)
		{
			if (item.SortDirection == SortDirection.Descending)
			{
				CrawledCategory crawledCategory = x;
				x = y;
				y = crawledCategory;
			}
			string text;
			num = (((text = item.SortColumn.ToUpperInvariant()) != null && text == "CATEGORYNAME") ? x.CategoryName.CompareTo(y.CategoryName) : 0);
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}
}
