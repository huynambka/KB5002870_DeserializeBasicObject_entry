using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class MySiteGradualUpgradeRedirectionWebPart : WebPart
{
	protected override void OnLoad(EventArgs e)
	{
		PersonalWebPartPage personalWebPartPage = (PersonalWebPartPage)(object)Page;
		_ = personalWebPartPage.MyProfile;
		if (base.WebPartManager.DisplayMode != WebPartManager.DesignDisplayMode && !base.DesignMode)
		{
			Hidden = true;
		}
		base.OnLoad(e);
	}
}
