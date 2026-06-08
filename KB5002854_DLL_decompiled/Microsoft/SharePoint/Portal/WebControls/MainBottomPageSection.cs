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
public class MainBottomPageSection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr height=\"100%\"><td class=\"ms-titleareaframe\" height=\"100%\" width=\"100%\"><div class=\"ms-titleareaframe\">");
		base.Render(output);
		output.Write("</div></td></tr>");
	}
}
