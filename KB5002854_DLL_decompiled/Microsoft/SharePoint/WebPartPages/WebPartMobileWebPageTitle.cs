using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartMobileWebPageTitle : SPMobileLabel
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Page is WebPartMobileWebPage webPartMobileWebPage)
		{
			base.Text = webPartMobileWebPage.TargetWebPartPageTitle;
		}
		base.Render(writer);
	}
}
