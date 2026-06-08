using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Security;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AdminCheckRightOnly : Control
{
	private PortalRight m_srRequiredRight;

	public string RequiredRight
	{
		set
		{
			m_srRequiredRight |= (PortalRight)Enum.Parse(typeof(PortalRight), value, ignoreCase: true);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		ULS.SendTraceTag(930116213u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, GetType().ToString() + "! Current user is: " + WindowsIdentity.GetCurrent().Name);
		if (PageContext.ServerAdminPage == PageInfo.GetPageInfo().PageContext)
		{
			try
			{
				SPGlobalAdmin val = new SPGlobalAdmin();
				if (!val.IsCurrentUserGlobalAdmin() && !val.IsCurrentUserMachineAdmin())
				{
					AdminCheck.RedirectToAccessDeniedPage();
				}
				return;
			}
			catch
			{
				AdminCheck.RedirectToAccessDeniedPage();
				return;
			}
		}
		base.OnInit(e);
	}
}
