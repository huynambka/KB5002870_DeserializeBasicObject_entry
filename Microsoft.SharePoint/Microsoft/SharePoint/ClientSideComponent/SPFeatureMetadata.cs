using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108D RID: 4237
	public class SPFeatureMetadata
	{
		// Token: 0x170033EF RID: 13295
		// (get) Token: 0x0600AB38 RID: 43832 RVA: 0x0044E161 File Offset: 0x0044C361
		// (set) Token: 0x0600AB39 RID: 43833 RVA: 0x0044E169 File Offset: 0x0044C369
		public string Name { get; set; }

		// Token: 0x170033F0 RID: 13296
		// (get) Token: 0x0600AB3A RID: 43834 RVA: 0x0044E172 File Offset: 0x0044C372
		// (set) Token: 0x0600AB3B RID: 43835 RVA: 0x0044E17A File Offset: 0x0044C37A
		public string Id { get; set; }

		// Token: 0x170033F1 RID: 13297
		// (get) Token: 0x0600AB3C RID: 43836 RVA: 0x0044E183 File Offset: 0x0044C383
		// (set) Token: 0x0600AB3D RID: 43837 RVA: 0x0044E18B File Offset: 0x0044C38B
		public string Description { get; set; }

		// Token: 0x170033F2 RID: 13298
		// (get) Token: 0x0600AB3E RID: 43838 RVA: 0x0044E194 File Offset: 0x0044C394
		// (set) Token: 0x0600AB3F RID: 43839 RVA: 0x0044E19C File Offset: 0x0044C39C
		public SPFeatureScope Scope { get; set; }
	}
}
