using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002428 RID: 9256
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DirectionalImage : Image
	{
		// Token: 0x17006D32 RID: 27954
		// (get) Token: 0x06016C09 RID: 93193 RVA: 0x008B0354 File Offset: 0x008AE554
		// (set) Token: 0x06016C0A RID: 93194 RVA: 0x008B0380 File Offset: 0x008AE580
		public override string ImageUrl
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRImageUrl;
				}
				return this.RTLImageUrl;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLImageUrl = value;
				this.LTRImageUrl = value;
			}
		}

		// Token: 0x17006D33 RID: 27955
		// (get) Token: 0x06016C0B RID: 93195 RVA: 0x008B039D File Offset: 0x008AE59D
		// (set) Token: 0x06016C0C RID: 93196 RVA: 0x008B03A5 File Offset: 0x008AE5A5
		public string LTRImageUrl { get; set; }

		// Token: 0x17006D34 RID: 27956
		// (get) Token: 0x06016C0D RID: 93197 RVA: 0x008B03AE File Offset: 0x008AE5AE
		// (set) Token: 0x06016C0E RID: 93198 RVA: 0x008B03B6 File Offset: 0x008AE5B6
		public string RTLImageUrl { get; set; }
	}
}
