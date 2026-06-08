using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class TimerJobHistoryControl : TimerJobsControl
{
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		int? num = SPRequestParameterUtility.TryGetValue<int?>(base.Request, "HistoryIndex");
		bool flag = !SPRequestParameterUtility.QueryStringEquals(base.Request, "HistoryPageForward", "false", StringComparison.OrdinalIgnoreCase);
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "HistoryId");
		if (num.HasValue && !string.IsNullOrEmpty(value))
		{
			((GridView)(object)GvItems).PageIndex = num.Value / ((GridView)(object)GvItems).PageSize;
			if (flag)
			{
				GvItems.PreviousPageIndex = ((GridView)(object)GvItems).PageIndex - 1;
				GvItems.PreviousPageLastRowDataKey = value;
			}
			else
			{
				GvItems.PreviousPageIndex = ((GridView)(object)GvItems).PageIndex + 1;
				GvItems.PreviousPageFirstRowDataKey = value;
			}
		}
	}

	protected void GridViewLoad(object sender, EventArgs e)
	{
		if (!base.IsPostBack && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(base.Request, "SelectedId")))
		{
			((Control)(object)GvItems).DataBind();
		}
	}

	protected void PageIndexChanged(object sender, EventArgs e)
	{
		if (base.IsPostBack)
		{
			((GridView)(object)GvItems).SelectedIndex = -1;
		}
	}

	protected void RowDataBound(object sender, GridViewRowEventArgs e)
	{
		if (!base.IsPostBack && e.Row.RowType == DataControlRowType.DataRow)
		{
			int rowIndex = e.Row.RowIndex;
			string text = ((GridView)(object)GvItems).DataKeys[rowIndex].Value.ToString();
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "SelectedId");
			if (!string.IsNullOrEmpty(value) && SPUtility.StsCompareStrings(value, text))
			{
				((GridView)(object)GvItems).SelectedIndex = rowIndex;
				e.Row.CssClass = ((GridView)(object)GvItems).SelectedRowStyle.CssClass;
			}
		}
	}
}
