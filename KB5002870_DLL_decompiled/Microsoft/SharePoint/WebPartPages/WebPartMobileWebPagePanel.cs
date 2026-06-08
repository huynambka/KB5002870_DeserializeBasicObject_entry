using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartMobileWebPagePanel : Panel
{
	public WebPartMobileWebPagePanel()
	{
		ID = WebPartMobileUtility.WebPartMobileContentPanelId;
		CssClass = "mb-page-content";
	}
}
