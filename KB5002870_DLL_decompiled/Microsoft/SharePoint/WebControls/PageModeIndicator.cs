using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PageModeIndicator : WebControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<b>" + SPHttpUtility.HtmlEncode(SPResource.GetString("PageModeVersion")) + "</b>&#160;");
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(Page);
		if (currentWebPartManager != null && currentWebPartManager.Personalization.Scope == PersonalizationScope.User)
		{
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PageInPersonalMode")));
		}
		else
		{
			writer.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("PageInSharedMode")));
		}
	}
}
