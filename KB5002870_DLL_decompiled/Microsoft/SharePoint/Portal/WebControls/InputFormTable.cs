using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormTable : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr width='100%'><td colspan='2'><table cellspacing='0' cellpadding='0' border='0' width='100%' class='ms-authoringcontrols'>");
		base.Render(output);
		output.Write("</table></td></tr>");
	}
}
