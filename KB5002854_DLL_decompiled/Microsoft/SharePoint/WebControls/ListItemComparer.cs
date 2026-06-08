using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

internal class ListItemComparer : Comparer<ListItem>
{
	public override int Compare(ListItem x, ListItem y)
	{
		if (x != null && y != null && x.Text != null && y.Text != null)
		{
			return x.Text.CompareTo(y.Text);
		}
		return 0;
	}
}
