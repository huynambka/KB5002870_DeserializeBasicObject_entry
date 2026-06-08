using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009FA RID: 2554
	internal class SPUpgradeSiteRequest
	{
		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x06006A8C RID: 27276 RVA: 0x00322B94 File Offset: 0x00320D94
		// (set) Token: 0x06006A8D RID: 27277 RVA: 0x00322B9C File Offset: 0x00320D9C
		public Guid SiteId { get; set; }

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x06006A8E RID: 27278 RVA: 0x00322BA5 File Offset: 0x00320DA5
		// (set) Token: 0x06006A8F RID: 27279 RVA: 0x00322BAD File Offset: 0x00320DAD
		public SPSiteUpgradeType UpgradeType { get; set; }

		// Token: 0x17001E36 RID: 7734
		// (get) Token: 0x06006A90 RID: 27280 RVA: 0x00322BB6 File Offset: 0x00320DB6
		// (set) Token: 0x06006A91 RID: 27281 RVA: 0x00322BBE File Offset: 0x00320DBE
		public bool SendEmail { get; set; }
	}
}
