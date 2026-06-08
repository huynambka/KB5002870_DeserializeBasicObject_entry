using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ServiceApplicationsGridView : SPGridView
{
	private bool alternateStyle;

	public ServiceApplicationsGridView()
	{
		((GridView)(object)this).GridLines = GridLines.None;
		((GridView)(object)this).CellSpacing = -1;
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		((WebControl)this).RenderContents(writer);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void OnRowCreated(GridViewRowEventArgs args)
	{
		((SPGridView)this).OnRowCreated(args);
		if (!(args.Row.DataItem is DataRowView dataRowView))
		{
			return;
		}
		string value = dataRowView["Indent"] as string;
		if (!string.IsNullOrEmpty(value) && bool.Parse(value))
		{
			string key = "padding-left";
			if (CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				key = "padding-right";
			}
			args.Row.Cells[0].Style[key] = "35px";
		}
		else
		{
			alternateStyle = !alternateStyle;
		}
		args.Row.CssClass = (alternateStyle ? "ms-alternatingstrong" : "");
	}
}
