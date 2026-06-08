using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002FB1 RID: 12209
	internal class WebPartInfoSorter : IComparer<WebPartInfo>
	{
		// Token: 0x0601D928 RID: 121128 RVA: 0x00A306E0 File Offset: 0x00A2E8E0
		public int Compare(WebPartInfo x, WebPartInfo y)
		{
			if (x == null || y == null)
			{
				ULS.SendTraceTag(943287156U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Why are the items sent to WebPartInfoSorter null?");
				return 0;
			}
			return string.Compare(x.Title, y.Title, false, CultureInfo.CurrentCulture);
		}
	}
}
