using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class GoBackButton : Control
{
	private HyperLink link;

	protected override void CreateChildControls()
	{
		link = new HyperLink();
		link.CssClass = "ms-lsmin ms-vb";
		link.Text = StringResourceManager.GetString((LocStringId)2448);
		link.NavigateUrl = "javascript:history.back()";
		Controls.Add(link);
		base.CreateChildControls();
	}
}
