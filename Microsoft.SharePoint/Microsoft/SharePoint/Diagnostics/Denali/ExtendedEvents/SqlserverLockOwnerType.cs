using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027C6 RID: 10182
	internal enum SqlserverLockOwnerType
	{
		// Token: 0x0400FBD6 RID: 64470
		Cursor = 2,
		// Token: 0x0400FBD7 RID: 64471
		ExclusiveXactWorkspace = 5,
		// Token: 0x0400FBD8 RID: 64472
		LastLockInfoOwner = 8,
		// Token: 0x0400FBD9 RID: 64473
		LockConflictNotificationObject = 6,
		// Token: 0x0400FBDA RID: 64474
		LockTableIterator,
		// Token: 0x0400FBDB RID: 64475
		Session = 3,
		// Token: 0x0400FBDC RID: 64476
		SharedXactWorkspace,
		// Token: 0x0400FBDD RID: 64477
		Transaction = 1
	}
}
