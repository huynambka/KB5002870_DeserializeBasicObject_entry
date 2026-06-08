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
public class ControlPanelLinkButton : LinkButtonLoc
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td>&nbsp;</td><td colspan=4 class=ms-propertysheet><img alt=\"\"\t");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("rect.gif"), output);
		output.Write("><img\talt=\"\" width=8 ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("blank.gif"), output);
		output.Write(">");
		base.Render(output);
		output.Write("</td></tr>");
	}
}
