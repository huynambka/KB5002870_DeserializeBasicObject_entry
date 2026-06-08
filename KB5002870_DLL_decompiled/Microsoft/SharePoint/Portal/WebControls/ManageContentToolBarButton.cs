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
public class ManageContentToolBarButton : ServerRelativeToolBarButton
{
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 256u);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)4;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		if (base.RequiredQueryStringParamsToInclude != null && base.RequiredQueryStringParamsToInclude.Length > 0)
		{
			base.RequiredQueryStringParamsToInclude += ";CatID";
		}
		else
		{
			base.RequiredQueryStringParamsToInclude = "CatID";
		}
		base.OnPreRender(e);
	}
}
