using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200348F RID: 13455
	internal class SiteQuota
	{
		// Token: 0x1700A1E6 RID: 41446
		// (get) Token: 0x0601F64C RID: 128588 RVA: 0x00ACA3E6 File Offset: 0x00AC85E6
		// (set) Token: 0x0601F64D RID: 128589 RVA: 0x00ACA3EE File Offset: 0x00AC85EE
		internal QuotaState QuotaState { get; set; }

		// Token: 0x1700A1E7 RID: 41447
		// (get) Token: 0x0601F64E RID: 128590 RVA: 0x00ACA3F7 File Offset: 0x00AC85F7
		// (set) Token: 0x0601F64F RID: 128591 RVA: 0x00ACA3FF File Offset: 0x00AC85FF
		internal long StorageQuota { get; set; }

		// Token: 0x1700A1E8 RID: 41448
		// (get) Token: 0x0601F650 RID: 128592 RVA: 0x00ACA408 File Offset: 0x00AC8608
		// (set) Token: 0x0601F651 RID: 128593 RVA: 0x00ACA410 File Offset: 0x00AC8610
		internal long StorageUsed { get; set; }
	}
}
