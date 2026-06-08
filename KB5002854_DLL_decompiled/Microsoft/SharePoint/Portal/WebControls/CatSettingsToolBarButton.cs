using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CatSettingsToolBarButton : ServerRelativeToolBarButton
{
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 2048u);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)1073741824;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}
}
