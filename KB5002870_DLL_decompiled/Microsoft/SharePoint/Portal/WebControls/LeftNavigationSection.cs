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
public class LeftNavigationSection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<table height=\"100%\" width=\"100%\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" class=\"ms-navframe\">");
		output.Write("<tr valign=\"top\">");
		output.Write("<!--Watermark table cell would go here-->");
		PageInfo pageInfo = PageInfo.GetPageInfo();
		if (pageInfo != null && pageInfo.PageContext == PageContext.ServerAdminPage)
		{
			output.Write("<td class='ms-cadminnav'>");
		}
		else
		{
			output.Write("<td>");
		}
		base.Render(output);
		output.Write("</td>");
		output.Write("</tr>");
		output.Write("</table>");
		output.Write("</td>");
	}
}
