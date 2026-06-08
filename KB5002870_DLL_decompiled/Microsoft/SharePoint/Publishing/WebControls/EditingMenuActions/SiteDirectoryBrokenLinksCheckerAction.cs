using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteDirectoryBrokenLinksCheckerAction : ConsoleAction
{
	private const int SiteDirTemplateId = 34;

	public override AuthoringStates RequiredStates => AuthoringStates.EmptyMask;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl => SiteAdminUrls.GetLayoutsDirUrl(localized: false, relativeToCurrentWeb: true) + "LinksCheckerWiz.aspx";

	public SiteDirectoryBrokenLinksCheckerAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("BrokenLinksScan"));
	}

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			return false;
		}
		if (contextWeb.WebTemplateId != 34)
		{
			return false;
		}
		return contextWeb.CurrentUser.IsSiteAdmin;
	}
}
