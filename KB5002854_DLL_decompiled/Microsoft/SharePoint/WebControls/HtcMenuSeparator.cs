using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtcMenuSeparator : HtcMenuItem
{
	public override void RenderAsPopup(HtmlTextWriter output)
	{
		RenderAsPopupStatic(output);
	}

	public static void RenderAsPopupStatic(HtmlTextWriter output)
	{
		output.Write("<ie:menuitem type=\"separator\"></ie:menuitem>");
	}
}
