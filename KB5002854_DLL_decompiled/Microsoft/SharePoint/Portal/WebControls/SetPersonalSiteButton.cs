using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SetPersonalSiteButton : SPLinkButton
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (!((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)68719476736L) || !UserProfileGlobal.IsWindowsAuth())
		{
			((Control)(object)this).Visible = false;
		}
		else
		{
			PersonalSpaceActionBar.RegisterActiveXScript(((Control)(object)this).Page, ((Control)(object)this).ClientID);
			((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)4504);
			((SPLinkButton)this).OnClientClick = "setPersonalSite();return false;";
			((WebControl)this).Attributes.Add("style", "display: none;");
		}
		((SPLinkButton)this).OnPreRender(e);
	}
}
