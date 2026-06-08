using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls;

internal class AllWebPartInfoSorter : IComparer<WebPartInfo>
{
	public int Compare(WebPartInfo x, WebPartInfo y)
	{
		if (x == null || y == null)
		{
			return 0;
		}
		int num = string.Compare(x.Group, y.Group, ignoreCase: false, CultureInfo.CurrentCulture);
		if (num == 0)
		{
			return string.Compare(x.Title, y.Title, ignoreCase: false, CultureInfo.CurrentCulture);
		}
		return num;
	}
}
