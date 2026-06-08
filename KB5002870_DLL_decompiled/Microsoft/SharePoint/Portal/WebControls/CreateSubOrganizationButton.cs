using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CreateSubOrganizationButton : SPLinkButton
{
	protected override void OnPreRender(EventArgs e)
	{
		((SPLinkButton)this).OnPreRender(e);
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
		if (profilePropertyLoader != null && profilePropertyLoader.Type == ProfileType.Organization)
		{
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)2078);
			((SPLinkButton)this).NavigateUrl = UserProfileGlobal.GetMySitePortalLayoutsUrl(SPServiceContext.Current, profilePropertyLoader.ProfileAdminCreatePageWithRedirect);
		}
	}
}
