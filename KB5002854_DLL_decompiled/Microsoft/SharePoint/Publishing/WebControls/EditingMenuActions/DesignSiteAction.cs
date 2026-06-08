using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DesignSiteAction : ConsoleAction
{
	public override AuthoringStates RequiredStates => AuthoringStates.IsPublishingSiteTrue;

	public override SPBasePermissions UserRights => CommonUtilities.DesignerRequiredRightsMask;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.DesignSite, SPContext.Current.Site);

	public override bool IsCurrentlyEnabled(AuthoringStates currentState)
	{
		return SPContext.Current.Site.Features[FeatureIds.HtmlDesign] != null;
	}
}
