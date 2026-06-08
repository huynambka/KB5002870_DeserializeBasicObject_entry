using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ToolBarSeparator : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarButton control must be a ToolBar control.");
		}
		if (toolBar.Orientation == ToolBarOrientation.Vertical)
		{
			ToolBarHelper.RenderHorizontalLineControl(output, null, null, ToolBarHelper.GetTitleCellClassName(toolBar.Orientation), ClientID);
			return;
		}
		output.Write("<td ");
		HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetSeparatorCellClassName(toolBar.Orientation), output);
		output.Write(">|</td>");
	}
}
