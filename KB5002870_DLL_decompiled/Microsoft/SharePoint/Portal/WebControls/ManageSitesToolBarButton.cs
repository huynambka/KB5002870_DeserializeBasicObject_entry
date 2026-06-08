using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ManageSitesToolBarButton : ToolBarButton
{
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 16384u);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		Visible = false;
	}
}
