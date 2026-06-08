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
public class BreadcrumbSection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<span>");
		for (int i = 0; i < Controls.Count; i = checked(i + 1))
		{
			if (i != 0)
			{
				output.Write(" &gt; ");
			}
			Controls[i].RenderControl(output);
		}
		output.Write("</span>");
	}
}
