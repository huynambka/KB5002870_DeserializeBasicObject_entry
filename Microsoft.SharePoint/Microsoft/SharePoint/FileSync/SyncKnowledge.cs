using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003470 RID: 13424
	internal class SyncKnowledge
	{
		// Token: 0x1700A191 RID: 41361
		// (get) Token: 0x0601F53B RID: 128315 RVA: 0x00AC337C File Offset: 0x00AC157C
		// (set) Token: 0x0601F53C RID: 128316 RVA: 0x00AC3384 File Offset: 0x00AC1584
		public string ExternalSecurityStateToken { get; set; }

		// Token: 0x1700A192 RID: 41362
		// (get) Token: 0x0601F53D RID: 128317 RVA: 0x00AC338D File Offset: 0x00AC158D
		// (set) Token: 0x0601F53E RID: 128318 RVA: 0x00AC3395 File Offset: 0x00AC1595
		public SyncKnowledgeFlags Flags { get; set; }

		// Token: 0x04019C03 RID: 105475
		public static SyncKnowledge Empty = new SyncKnowledge();
	}
}
