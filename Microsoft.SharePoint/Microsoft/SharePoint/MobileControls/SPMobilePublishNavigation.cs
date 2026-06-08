using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002678 RID: 9848
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePublishNavigation : SPMobilePostsSaveNavigation
	{
		// Token: 0x1700730C RID: 29452
		// (get) Token: 0x06017D62 RID: 97634 RVA: 0x00908290 File Offset: 0x00906490
		protected override bool DisplayNavigation
		{
			get
			{
				return this.List != null && base.DisplayNavigation && this.AllowApprove(this.List);
			}
		}

		// Token: 0x06017D63 RID: 97635 RVA: 0x009082B4 File Offset: 0x009064B4
		public override bool TrySaveItem()
		{
			if (this.List != null && this.List.EnableModeration)
			{
				string text = "_ModerationStatus";
				this.ListItem[text] = 0;
			}
			return base.TrySaveItem();
		}
	}
}
