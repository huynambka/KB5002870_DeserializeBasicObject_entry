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

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003501 RID: 13569
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardUserLabel : Label
	{
		// Token: 0x0601F9D9 RID: 129497 RVA: 0x00AF82F4 File Offset: 0x00AF64F4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(1667641910U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileGroupBoardUserLabel.OnLoad: {0} is null.", new object[] { contextWeb });
			}
			if (SPUtility.IsAnonymousAccess)
			{
				base.Text = SPResource.GetString("MobilePersonNotInUserInfoMessage", new object[0]);
				return;
			}
			SPUser byIDNoThrow = contextWeb.SiteUsers.GetByIDNoThrow(GroupBoardMobileUtility.GetCurrentUserId());
			base.Text = ((byIDNoThrow != null) ? byIDNoThrow.Name : SPResource.GetString("MobilePersonNotInUserInfoMessage", new object[0]));
		}
	}
}
