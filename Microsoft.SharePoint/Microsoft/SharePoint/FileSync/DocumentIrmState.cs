using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200345E RID: 13406
	internal class DocumentIrmState
	{
		// Token: 0x1700A13C RID: 41276
		// (get) Token: 0x0601F456 RID: 128086 RVA: 0x00AC0B4B File Offset: 0x00ABED4B
		// (set) Token: 0x0601F457 RID: 128087 RVA: 0x00AC0B53 File Offset: 0x00ABED53
		public bool Enabled { get; set; }

		// Token: 0x1700A13D RID: 41277
		// (get) Token: 0x0601F458 RID: 128088 RVA: 0x00AC0B5C File Offset: 0x00ABED5C
		// (set) Token: 0x0601F459 RID: 128089 RVA: 0x00AC0B64 File Offset: 0x00ABED64
		public int DocumentAccessExpireDays { get; set; }

		// Token: 0x1700A13E RID: 41278
		// (get) Token: 0x0601F45A RID: 128090 RVA: 0x00AC0B6D File Offset: 0x00ABED6D
		// (set) Token: 0x0601F45B RID: 128091 RVA: 0x00AC0B75 File Offset: 0x00ABED75
		public int PolicyState { get; set; }
	}
}
