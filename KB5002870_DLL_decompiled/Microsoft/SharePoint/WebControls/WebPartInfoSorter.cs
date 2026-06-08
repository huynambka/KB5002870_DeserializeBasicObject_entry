using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebControls;

internal class WebPartInfoSorter : IComparer<WebPartInfo>
{
	public int Compare(WebPartInfo x, WebPartInfo y)
	{
		if (x == null || y == null)
		{
			ULS.SendTraceTag(943287156u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Why are the items sent to WebPartInfoSorter null?");
			return 0;
		}
		return string.Compare(x.Title, y.Title, ignoreCase: false, CultureInfo.CurrentCulture);
	}
}
