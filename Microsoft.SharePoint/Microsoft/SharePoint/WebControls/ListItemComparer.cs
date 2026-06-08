using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200356B RID: 13675
	internal class ListItemComparer : Comparer<ListItem>
	{
		// Token: 0x0601FD31 RID: 130353 RVA: 0x00B07888 File Offset: 0x00B05A88
		public override int Compare(ListItem x, ListItem y)
		{
			if (x != null && y != null && x.Text != null && y.Text != null)
			{
				return x.Text.CompareTo(y.Text);
			}
			return 0;
		}
	}
}
