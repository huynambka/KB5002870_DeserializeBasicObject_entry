using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011E8 RID: 4584
	internal class SyncResult
	{
		// Token: 0x17003717 RID: 14103
		// (get) Token: 0x0600B6D9 RID: 46809 RVA: 0x00495AD0 File Offset: 0x00493CD0
		// (set) Token: 0x0600B6DA RID: 46810 RVA: 0x00495AD8 File Offset: 0x00493CD8
		public string SyncData { get; set; }

		// Token: 0x17003718 RID: 14104
		// (get) Token: 0x0600B6DB RID: 46811 RVA: 0x00495AE1 File Offset: 0x00493CE1
		// (set) Token: 0x0600B6DC RID: 46812 RVA: 0x00495AE9 File Offset: 0x00493CE9
		public SyncCodes SyncStatus { get; set; }
	}
}
