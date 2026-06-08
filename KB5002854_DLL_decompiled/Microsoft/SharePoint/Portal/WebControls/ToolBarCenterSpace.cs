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
public class ToolBarCenterSpace : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		if (!(Parent is ToolBar toolBar))
		{
			throw new InvalidOperationException("The parent control of a ToolBarButton control must be a ToolBar control.");
		}
		output.Write("<td width=\"100%\" ");
		HttpEncodingUtility.HtmlAttributeEncode("class", ToolBarHelper.GetSeparatorCellClassName(toolBar.Orientation), output);
		output.Write("><img alt=\"\" ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedImageUrl("trans.gif"), output);
		output.Write("></td>");
	}
}
