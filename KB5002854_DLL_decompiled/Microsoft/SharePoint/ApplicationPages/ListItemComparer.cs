using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ListItemComparer : Comparer<ListItem>
{
	public override int Compare(ListItem a, ListItem b)
	{
		return a.Text.CompareTo(b.Text);
	}
}
