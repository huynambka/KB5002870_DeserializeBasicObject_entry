using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ModifyNavigationAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingSiteTrue;

	public override SPBasePermissions UserRights => (SPBasePermissions)262144;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.NavigationSettings);
}
