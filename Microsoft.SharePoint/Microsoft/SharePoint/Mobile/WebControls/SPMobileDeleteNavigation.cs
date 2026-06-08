using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025C0 RID: 9664
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileDeleteNavigation : SPMobileButtonNavigation
	{
		// Token: 0x1700712A RID: 28970
		// (get) Token: 0x06017944 RID: 96580 RVA: 0x008F9584 File Offset: 0x008F7784
		// (set) Token: 0x06017945 RID: 96581 RVA: 0x008F95AA File Offset: 0x008F77AA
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

		// Token: 0x06017946 RID: 96582 RVA: 0x008F95B3 File Offset: 0x008F77B3
		public virtual void DeleteItem()
		{
			if (base.RecycleBinEnabled)
			{
				this.ListItem.Recycle();
				return;
			}
			this.ListItem.Delete();
		}

		// Token: 0x06017947 RID: 96583 RVA: 0x008F95D5 File Offset: 0x008F77D5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnClick(object sender, EventArgs e)
		{
			this.DeleteItem();
			SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}
	}
}
