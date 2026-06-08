using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteSettingsAction : ConsoleAction
{
	public override SPBasePermissions UserRights => (SPBasePermissions)1082132480;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.SiteSettings);

	public SiteSettingsAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("ModifySettings"));
	}
}
