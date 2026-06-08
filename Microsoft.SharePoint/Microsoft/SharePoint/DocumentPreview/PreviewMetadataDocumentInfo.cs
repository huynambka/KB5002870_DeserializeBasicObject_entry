using System;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019F7 RID: 6647
	public sealed class PreviewMetadataDocumentInfo
	{
		// Token: 0x06010C0E RID: 68622 RVA: 0x0067C08C File Offset: 0x0067A28C
		public PreviewMetadataDocumentInfo(Guid tenantId, Guid documentId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId)
		{
			this.TenantId = tenantId;
			this.DocumentId = documentId;
			this.WebId = webId;
			this.SiteId = siteId;
			this.ListId = listId;
			this.CrawlUrl = crawlUrl;
			this.SearchDocumentId = searchDocumentId;
		}

		// Token: 0x170052F7 RID: 21239
		// (get) Token: 0x06010C0F RID: 68623 RVA: 0x0067C0C9 File Offset: 0x0067A2C9
		// (set) Token: 0x06010C10 RID: 68624 RVA: 0x0067C0D1 File Offset: 0x0067A2D1
		public Guid TenantId { get; private set; }

		// Token: 0x170052F8 RID: 21240
		// (get) Token: 0x06010C11 RID: 68625 RVA: 0x0067C0DA File Offset: 0x0067A2DA
		// (set) Token: 0x06010C12 RID: 68626 RVA: 0x0067C0E2 File Offset: 0x0067A2E2
		public Guid DocumentId { get; private set; }

		// Token: 0x170052F9 RID: 21241
		// (get) Token: 0x06010C13 RID: 68627 RVA: 0x0067C0EB File Offset: 0x0067A2EB
		// (set) Token: 0x06010C14 RID: 68628 RVA: 0x0067C0F3 File Offset: 0x0067A2F3
		public Guid WebId { get; private set; }

		// Token: 0x170052FA RID: 21242
		// (get) Token: 0x06010C15 RID: 68629 RVA: 0x0067C0FC File Offset: 0x0067A2FC
		// (set) Token: 0x06010C16 RID: 68630 RVA: 0x0067C104 File Offset: 0x0067A304
		public Guid SiteId { get; private set; }

		// Token: 0x170052FB RID: 21243
		// (get) Token: 0x06010C17 RID: 68631 RVA: 0x0067C10D File Offset: 0x0067A30D
		// (set) Token: 0x06010C18 RID: 68632 RVA: 0x0067C115 File Offset: 0x0067A315
		public Guid ListId { get; private set; }

		// Token: 0x170052FC RID: 21244
		// (get) Token: 0x06010C19 RID: 68633 RVA: 0x0067C11E File Offset: 0x0067A31E
		// (set) Token: 0x06010C1A RID: 68634 RVA: 0x0067C126 File Offset: 0x0067A326
		public string CrawlUrl { get; private set; }

		// Token: 0x170052FD RID: 21245
		// (get) Token: 0x06010C1B RID: 68635 RVA: 0x0067C12F File Offset: 0x0067A32F
		// (set) Token: 0x06010C1C RID: 68636 RVA: 0x0067C137 File Offset: 0x0067A337
		public long SearchDocumentId { get; private set; }
	}
}
