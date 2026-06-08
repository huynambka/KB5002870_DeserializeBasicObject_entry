using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormExtraIndentation : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td class=\"ms-formspacer\"><img alt=\"\" src=\"{0}\" width=\"10\"/></td><td  class=\"ms-authoringcontrols\" width=\"100%\" {1}>", ResourceFilePath.GetResourceFileUrl(ResourceFileContext.GlobalAdminImage, "empty.gif"), string.Empty);
		output.Write("<table cellpadding='0' cellspacing='0' border='0'>");
		base.Render(output);
		output.Write("</table>");
		output.Write("</td></tr>");
	}
}
