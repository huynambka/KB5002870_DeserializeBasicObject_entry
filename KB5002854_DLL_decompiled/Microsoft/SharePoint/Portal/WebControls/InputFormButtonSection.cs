using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormButtonSection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td colspan=\"3\" class='ms-sectionline' height='2'><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("empty.gif"), output);
		output.Write("/></td></tr><tr><td colspan='3' ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetRightAlignValue(), output);
		output.Write("><br/>");
		base.Render(output);
		output.Write("</td></tr><tr><td colspan=\"3\" height=\"30\"><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("empty.gif"), output);
		output.Write("/></td></tr>");
	}
}
