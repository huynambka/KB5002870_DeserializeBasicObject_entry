using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Extended.Administration.Common;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class CrawledPropertyComparer : IComparer<CrawledProperty>
{
	private List<ExtendedSearchSort> listComparer;

	internal CrawledPropertyComparer(List<ExtendedSearchSort> listSort)
	{
		listComparer = listSort;
	}

	public int Compare(CrawledProperty x, CrawledProperty y)
	{
		int num = 0;
		if (listComparer.Count == 0)
		{
			return num;
		}
		foreach (ExtendedSearchSort item in listComparer)
		{
			if (item.SortDirection == SortDirection.Descending)
			{
				CrawledProperty crawledProperty = x;
				x = y;
				y = crawledProperty;
			}
			string text;
			num = (((text = item.SortColumn.ToUpperInvariant()) != null && text == "CRAWLEDPROPERTYNAME") ? x.CrawledPropertyName.CompareTo(y.CrawledPropertyName) : 0);
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}
}
