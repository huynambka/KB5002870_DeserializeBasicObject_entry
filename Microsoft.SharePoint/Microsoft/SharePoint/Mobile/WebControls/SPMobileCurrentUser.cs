using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258D RID: 9613
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileCurrentUser : Label
	{
		// Token: 0x06017868 RID: 96360 RVA: 0x008F63BC File Offset: 0x008F45BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			string currentUserName = SPMobileUtility.GetCurrentUserName(this.Context);
			if (!string.IsNullOrEmpty(currentUserName))
			{
				base.Text = SPHttpUtility.HtmlEncode(currentUserName);
			}
			base.OnLoad(e);
		}
	}
}
