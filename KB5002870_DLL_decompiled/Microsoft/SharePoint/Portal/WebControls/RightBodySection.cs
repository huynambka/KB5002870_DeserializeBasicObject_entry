using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class RightBodySection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<td class='ms-colspace'>&nbsp;</td>");
		output.Write("<td class='ms-pbody' valign='top' width=\"100%\" style=\"padding-left: 3px; padding-right: 10px;\">");
		base.Render(output);
		output.Write("</td></tr>");
		output.Write("</table>");
	}
}
