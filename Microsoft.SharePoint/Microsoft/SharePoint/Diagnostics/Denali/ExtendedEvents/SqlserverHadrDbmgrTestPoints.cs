using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020027A0 RID: 10144
	internal enum SqlserverHadrDbmgrTestPoints
	{
		// Token: 0x0400F9D8 RID: 63960
		TestPointDisJoinBackupLSNs = 13,
		// Token: 0x0400F9D9 RID: 63961
		TestPointEstablishDBRecv = 6,
		// Token: 0x0400F9DA RID: 63962
		TestPointEstablishDBSend = 5,
		// Token: 0x0400F9DB RID: 63963
		TestPointFileHeaderUpdate = 1,
		// Token: 0x0400F9DC RID: 63964
		TestPointFileHeaderUpdateFileStream,
		// Token: 0x0400F9DD RID: 63965
		TestPointFileHeaderUpdateFullText,
		// Token: 0x0400F9DE RID: 63966
		TestPointFileHeaderUpdateFullTextMetadataInMaster,
		// Token: 0x0400F9DF RID: 63967
		TestPointJoinBootPageUpdateAfter = 10,
		// Token: 0x0400F9E0 RID: 63968
		TestPointJoinBootPageUpdateBefore = 9,
		// Token: 0x0400F9E1 RID: 63969
		TestPointJoinFileHeaderUpdate = 7,
		// Token: 0x0400F9E2 RID: 63970
		TestPointJoinFileHeaderUpdateFileStream,
		// Token: 0x0400F9E3 RID: 63971
		TestPointJoinMDCommitAfter = 12,
		// Token: 0x0400F9E4 RID: 63972
		TestPointJoinMDCommitBefore = 11,
		// Token: 0x0400F9E5 RID: 63973
		TestPointLast = 25,
		// Token: 0x0400F9E6 RID: 63974
		TestPointNULL = 0,
		// Token: 0x0400F9E7 RID: 63975
		TestPointPersistAGConfigAfter = 24,
		// Token: 0x0400F9E8 RID: 63976
		TestPointPersistAGConfigBefore = 23,
		// Token: 0x0400F9E9 RID: 63977
		TestPointUndoProcessPage = 14,
		// Token: 0x0400F9EA RID: 63978
		TestPointUpdateAGDBAfter = 18,
		// Token: 0x0400F9EB RID: 63979
		TestPointUpdateAGDBBefore = 17,
		// Token: 0x0400F9EC RID: 63980
		TestPointUpdateAGDBReplicaAfter = 20,
		// Token: 0x0400F9ED RID: 63981
		TestPointUpdateAGDBReplicaBefore = 19,
		// Token: 0x0400F9EE RID: 63982
		TestPointUpdateAGDBReplicaNoCommitAfter = 22,
		// Token: 0x0400F9EF RID: 63983
		TestPointUpdateAGDBReplicaNoCommitBefore = 21,
		// Token: 0x0400F9F0 RID: 63984
		TestPointUpdateSuspendResumeAfter = 16,
		// Token: 0x0400F9F1 RID: 63985
		TestPointUpdateSuspendResumeBefore = 15
	}
}
