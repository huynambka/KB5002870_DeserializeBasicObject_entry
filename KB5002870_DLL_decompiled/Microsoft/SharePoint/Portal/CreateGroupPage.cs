using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CreateGroupPage : LayoutsPageBase
{
	private static readonly Guid DontRedirectGroupifyKillSwitch = new Guid("7EAFE417-A7F8-41C9-BC26-BE5CC1C825FD");

	private static readonly Guid PreserveQueryStringKillSwitch = new Guid("AD44E644-4AE0-4548-8327-3E18ECEAA152");

	public CreateGroupPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!SPKillSwitch.IsActivated(PreserveQueryStringKillSwitch, "04/13/2018", "Keep the query string through xgeo redirect"))
		{
			_ = SPAlternateUrl.ContextUri.Query;
		}
	}
}
