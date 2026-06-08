using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileGroupBoardUserLabel : Label
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(1667641910u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileGroupBoardUserLabel.OnLoad: {0} is null.", contextWeb);
		}
		if (SPUtility.IsAnonymousAccess)
		{
			base.Text = SPResource.GetString("MobilePersonNotInUserInfoMessage");
			return;
		}
		SPUser byIDNoThrow = contextWeb.SiteUsers.GetByIDNoThrow(GroupBoardMobileUtility.GetCurrentUserId());
		base.Text = ((byIDNoThrow != null) ? byIDNoThrow.Name : SPResource.GetString("MobilePersonNotInUserInfoMessage"));
	}
}
