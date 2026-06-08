using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ControlPanelWideCanvas : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td>&nbsp;</td><td class=ms-propertysheet\tcolspan=4>");
		base.Render(output);
		output.Write("</td></tr>");
	}
}
