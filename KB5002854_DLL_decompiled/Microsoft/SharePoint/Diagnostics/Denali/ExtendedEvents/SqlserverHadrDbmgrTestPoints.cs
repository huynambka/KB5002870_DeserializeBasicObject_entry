namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverHadrDbmgrTestPoints
{
	TestPointDisJoinBackupLSNs = 13,
	TestPointEstablishDBRecv = 6,
	TestPointEstablishDBSend = 5,
	TestPointFileHeaderUpdate = 1,
	TestPointFileHeaderUpdateFileStream = 2,
	TestPointFileHeaderUpdateFullText = 3,
	TestPointFileHeaderUpdateFullTextMetadataInMaster = 4,
	TestPointJoinBootPageUpdateAfter = 10,
	TestPointJoinBootPageUpdateBefore = 9,
	TestPointJoinFileHeaderUpdate = 7,
	TestPointJoinFileHeaderUpdateFileStream = 8,
	TestPointJoinMDCommitAfter = 12,
	TestPointJoinMDCommitBefore = 11,
	TestPointLast = 25,
	TestPointNULL = 0,
	TestPointPersistAGConfigAfter = 24,
	TestPointPersistAGConfigBefore = 23,
	TestPointUndoProcessPage = 14,
	TestPointUpdateAGDBAfter = 18,
	TestPointUpdateAGDBBefore = 17,
	TestPointUpdateAGDBReplicaAfter = 20,
	TestPointUpdateAGDBReplicaBefore = 19,
	TestPointUpdateAGDBReplicaNoCommitAfter = 22,
	TestPointUpdateAGDBReplicaNoCommitBefore = 21,
	TestPointUpdateSuspendResumeAfter = 16,
	TestPointUpdateSuspendResumeBefore = 15
}
