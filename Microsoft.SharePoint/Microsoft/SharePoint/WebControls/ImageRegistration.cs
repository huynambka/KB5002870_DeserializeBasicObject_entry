using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200221E RID: 8734
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ImageRegistration : Image
	{
		// Token: 0x060156F9 RID: 87801 RVA: 0x0083E2DB File Offset: 0x0083C4DB
		public ImageRegistration()
		{
		}

		// Token: 0x060156FA RID: 87802 RVA: 0x0083E2E3 File Offset: 0x0083C4E3
		internal ImageRegistration(string url)
		{
			this.ImageUrl = url;
		}

		// Token: 0x060156FB RID: 87803 RVA: 0x0083E2F2 File Offset: 0x0083C4F2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			ImageLink.AddImageToPage(this);
			if (this.Hide)
			{
				this.Visible = false;
			}
			base.OnPreRender(e);
		}

		// Token: 0x170065EA RID: 26090
		// (get) Token: 0x060156FC RID: 87804 RVA: 0x0083E310 File Offset: 0x0083C510
		// (set) Token: 0x060156FD RID: 87805 RVA: 0x0083E318 File Offset: 0x0083C518
		public bool Hide
		{
			get
			{
				return this.hide;
			}
			set
			{
				this.hide = value;
			}
		}

		// Token: 0x170065EB RID: 26091
		// (get) Token: 0x060156FE RID: 87806 RVA: 0x0083E321 File Offset: 0x0083C521
		// (set) Token: 0x060156FF RID: 87807 RVA: 0x0083E329 File Offset: 0x0083C529
		public bool IsCssRelated
		{
			get
			{
				return this.cssRelated;
			}
			set
			{
				this.cssRelated = value;
			}
		}

		// Token: 0x0400DE3A RID: 56890
		private bool hide;

		// Token: 0x0400DE3B RID: 56891
		private bool cssRelated;
	}
}
