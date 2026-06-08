using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ManageSiteAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)67108864;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.SiteManager) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery));

	public ManageSiteAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ManageSite"));
	}
}
