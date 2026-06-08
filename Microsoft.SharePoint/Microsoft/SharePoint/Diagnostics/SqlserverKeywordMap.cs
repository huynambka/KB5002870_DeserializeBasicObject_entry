using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AB0 RID: 10928
	internal enum SqlserverKeywordMap
	{
		// Token: 0x0401138F RID: 70543
		Broker = 1,
		// Token: 0x04011390 RID: 70544
		Server,
		// Token: 0x04011391 RID: 70545
		Database = 4,
		// Token: 0x04011392 RID: 70546
		Cursor = 8,
		// Token: 0x04011393 RID: 70547
		Transactions = 16,
		// Token: 0x04011394 RID: 70548
		Io = 32,
		// Token: 0x04011395 RID: 70549
		Lock = 64,
		// Token: 0x04011396 RID: 70550
		Execution = 128,
		// Token: 0x04011397 RID: 70551
		Latch = 256,
		// Token: 0x04011398 RID: 70552
		Exception = 512,
		// Token: 0x04011399 RID: 70553
		Clr = 1024,
		// Token: 0x0401139A RID: 70554
		Errors = 2048,
		// Token: 0x0401139B RID: 70555
		Memory = 4096,
		// Token: 0x0401139C RID: 70556
		AccessMethods = 8192,
		// Token: 0x0401139D RID: 70557
		ChangeTracking = 16384,
		// Token: 0x0401139E RID: 70558
		DeadlockMonitor = 32768,
		// Token: 0x0401139F RID: 70559
		CdcLogscan = 65536,
		// Token: 0x040113A0 RID: 70560
		Replication = 131072
	}
}
