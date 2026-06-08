using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000984 RID: 2436
	internal class SPPreviewSiteInfo
	{
		// Token: 0x17001C84 RID: 7300
		// (get) Token: 0x060064C2 RID: 25794 RVA: 0x002F8118 File Offset: 0x002F6318
		// (set) Token: 0x060064C3 RID: 25795 RVA: 0x002F8120 File Offset: 0x002F6320
		public Guid SiteId { get; set; }

		// Token: 0x17001C85 RID: 7301
		// (get) Token: 0x060064C4 RID: 25796 RVA: 0x002F8129 File Offset: 0x002F6329
		// (set) Token: 0x060064C5 RID: 25797 RVA: 0x002F8131 File Offset: 0x002F6331
		public Guid SourceSiteId { get; set; }

		// Token: 0x17001C86 RID: 7302
		// (get) Token: 0x060064C6 RID: 25798 RVA: 0x002F813A File Offset: 0x002F633A
		// (set) Token: 0x060064C7 RID: 25799 RVA: 0x002F8142 File Offset: 0x002F6342
		public DateTime ExpirationDate { get; set; }

		// Token: 0x17001C87 RID: 7303
		// (get) Token: 0x060064C8 RID: 25800 RVA: 0x002F814B File Offset: 0x002F634B
		// (set) Token: 0x060064C9 RID: 25801 RVA: 0x002F8153 File Offset: 0x002F6353
		public Guid SiteSubscriptionId { get; set; }
	}
}
