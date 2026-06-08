using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025B8 RID: 9656
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDispFormNavigationLink : SPMobileDispFormNavigation
	{
		// Token: 0x06017926 RID: 96550 RVA: 0x008F8DC8 File Offset: 0x008F6FC8
		protected override Control CreateLinkControl()
		{
			Control control = null;
			if (this.DisplayNavigation && !string.IsNullOrEmpty(this.Text))
			{
				if (!string.IsNullOrEmpty(this.Url))
				{
					control = new SPMobileStripLink
					{
						Text = this.Text,
						NavigateUrl = this.Url
					};
				}
				else
				{
					control = new Label
					{
						Text = this.Text
					};
				}
			}
			return control;
		}
	}
}
