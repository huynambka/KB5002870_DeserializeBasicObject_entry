using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258C RID: 9612
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFormDigest : FormDigest
	{
		// Token: 0x170070DF RID: 28895
		// (get) Token: 0x06017863 RID: 96355 RVA: 0x008F6360 File Offset: 0x008F4560
		internal string FormDigestName
		{
			get
			{
				return "__REQUESTDIGEST";
			}
		}

		// Token: 0x170070E0 RID: 28896
		// (get) Token: 0x06017864 RID: 96356 RVA: 0x008F6368 File Offset: 0x008F4568
		// (set) Token: 0x06017865 RID: 96357 RVA: 0x008F6392 File Offset: 0x008F4592
		internal string FormDigest
		{
			get
			{
				object obj = this.ViewState[this.FormDigestName];
				return Convert.ToString(obj, CultureInfo.InvariantCulture);
			}
			set
			{
				this.ViewState[this.FormDigestName] = value;
			}
		}

		// Token: 0x06017866 RID: 96358 RVA: 0x008F63A6 File Offset: 0x008F45A6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.FormDigest = base.DigestValue;
		}
	}
}
