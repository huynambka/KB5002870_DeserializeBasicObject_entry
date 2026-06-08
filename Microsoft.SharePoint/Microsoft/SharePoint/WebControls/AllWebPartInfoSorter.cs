using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002FB2 RID: 12210
	internal class AllWebPartInfoSorter : IComparer<WebPartInfo>
	{
		// Token: 0x0601D92A RID: 121130 RVA: 0x00A30720 File Offset: 0x00A2E920
		public int Compare(WebPartInfo x, WebPartInfo y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			int num = string.Compare(x.Group, y.Group, false, CultureInfo.CurrentCulture);
			if (num == 0)
			{
				return string.Compare(x.Title, y.Title, false, CultureInfo.CurrentCulture);
			}
			return num;
		}
	}
}
