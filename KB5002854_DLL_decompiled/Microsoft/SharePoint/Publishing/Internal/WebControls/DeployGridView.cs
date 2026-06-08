using System;
using System.Data;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DeployGridView : SPGridView
{
	public delegate void PathBoundEventHandler(object sender, EventArgs e);

	public event PathBoundEventHandler PathBound;

	protected override void OnRowDataBound(GridViewRowEventArgs eventArgs)
	{
		if (eventArgs.Row.RowType == DataControlRowType.DataRow)
		{
			Style style = new Style();
			style.CssClass = "ms-gb";
			if (((DataRowView)eventArgs.Row.DataItem).Row.ItemArray[0].ToString().Equals("0"))
			{
				foreach (TableCell cell in eventArgs.Row.Cells)
				{
					cell.ApplyStyle(style);
				}
				firePathBoundEvent(new EventArgs());
			}
		}
		((GridView)this).OnRowDataBound(eventArgs);
	}

	private void firePathBoundEvent(EventArgs e)
	{
		if (this.PathBound != null)
		{
			this.PathBound(this, e);
		}
	}
}
