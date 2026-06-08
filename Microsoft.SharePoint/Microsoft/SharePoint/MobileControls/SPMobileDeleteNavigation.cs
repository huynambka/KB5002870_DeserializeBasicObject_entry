using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200266C RID: 9836
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDeleteNavigation : SPMobileButtonNavigation
	{
		// Token: 0x170072F4 RID: 29428
		// (get) Token: 0x06017D2F RID: 97583 RVA: 0x00907964 File Offset: 0x00905B64
		// (set) Token: 0x06017D30 RID: 97584 RVA: 0x0090798A File Offset: 0x00905B8A
		public override string RedirectUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (string.IsNullOrEmpty(base.RedirectUrl))
				{
					base.RedirectUrl = SPMobileUtility.GetViewUrl(this.List);
				}
				return base.RedirectUrl;
			}
			set
			{
				base.RedirectUrl = value;
			}
		}

		// Token: 0x06017D31 RID: 97585 RVA: 0x00907993 File Offset: 0x00905B93
		public virtual void DeleteItem()
		{
			if (base.RecycleBinEnabled)
			{
				this.ListItem.Recycle();
				return;
			}
			this.ListItem.Delete();
		}

		// Token: 0x06017D32 RID: 97586 RVA: 0x009079B5 File Offset: 0x00905BB5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnClick(object sender, EventArgs e)
		{
			this.DeleteItem();
			SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}
	}
}
