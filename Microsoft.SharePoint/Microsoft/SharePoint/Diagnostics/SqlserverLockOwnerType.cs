using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AB4 RID: 10932
	internal enum SqlserverLockOwnerType
	{
		// Token: 0x04011455 RID: 70741
		Transaction = 1,
		// Token: 0x04011456 RID: 70742
		Cursor,
		// Token: 0x04011457 RID: 70743
		Session,
		// Token: 0x04011458 RID: 70744
		SharedXactWorkspace,
		// Token: 0x04011459 RID: 70745
		ExclusiveXactWorkspace,
		// Token: 0x0401145A RID: 70746
		WaitForResultsNotificationObject,
		// Token: 0x0401145B RID: 70747
		LockTableIterator,
		// Token: 0x0401145C RID: 70748
		LastLockInfoOwner
	}
}
