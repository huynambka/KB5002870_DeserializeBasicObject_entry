using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002811 RID: 10257
	internal enum SqlserverTransactionIsolationLevel
	{
		// Token: 0x0401017D RID: 65917
		ReadUncommitted = 256,
		// Token: 0x0401017E RID: 65918
		ReadCommitted = 4096,
		// Token: 0x0401017F RID: 65919
		RepeatableRead = 65536,
		// Token: 0x04010180 RID: 65920
		Serializable = 1048576
	}
}
