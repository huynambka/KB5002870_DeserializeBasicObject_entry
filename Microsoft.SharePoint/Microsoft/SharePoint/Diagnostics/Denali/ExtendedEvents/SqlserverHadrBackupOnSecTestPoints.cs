using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002793 RID: 10131
	internal enum SqlserverHadrBackupOnSecTestPoints
	{
		// Token: 0x0400F982 RID: 63874
		TestPointBackupFileClosed = 4,
		// Token: 0x0400F983 RID: 63875
		TestPointBeforeCommitOnPrimary,
		// Token: 0x0400F984 RID: 63876
		TestPointBeforeLockRelease,
		// Token: 0x0400F985 RID: 63877
		TestPointInitInfoSentFromPrimary = 2,
		// Token: 0x0400F986 RID: 63878
		TestPointLast = 8,
		// Token: 0x0400F987 RID: 63879
		TestPointLockTakenOnPrimary = 1,
		// Token: 0x0400F988 RID: 63880
		TestPointLockTakenOnSecondary = 3,
		// Token: 0x0400F989 RID: 63881
		TestPointNULL = 0,
		// Token: 0x0400F98A RID: 63882
		TestPointWithinDataBackup = 7
	}
}
