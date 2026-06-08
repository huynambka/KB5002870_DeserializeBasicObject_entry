using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreateNewSiteAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.EmptyMask;

	public override SPBasePermissions UserRights => (SPBasePermissions)8388608;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.CreateSite);

	public CreateNewSiteAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("CreateNewSite"));
	}
}
