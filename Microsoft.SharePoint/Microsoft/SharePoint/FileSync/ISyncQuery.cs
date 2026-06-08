using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200347B RID: 13435
	internal interface ISyncQuery
	{
		// Token: 0x1700A1B3 RID: 41395
		// (get) Token: 0x0601F5A0 RID: 128416
		QueryType QueryType { get; }

		// Token: 0x1700A1B4 RID: 41396
		// (get) Token: 0x0601F5A1 RID: 128417
		// (set) Token: 0x0601F5A2 RID: 128418
		IPagingKnowledge PageKnowledge { get; set; }

		// Token: 0x1700A1B5 RID: 41397
		// (get) Token: 0x0601F5A3 RID: 128419
		// (set) Token: 0x0601F5A4 RID: 128420
		ISyncView View { get; set; }

		// Token: 0x1700A1B6 RID: 41398
		// (get) Token: 0x0601F5A5 RID: 128421
		ResyncSupportFlags ResyncSupport { get; }

		// Token: 0x1700A1B7 RID: 41399
		// (get) Token: 0x0601F5A6 RID: 128422
		SyncKnowledge SyncKnowledge { get; }
	}
}
