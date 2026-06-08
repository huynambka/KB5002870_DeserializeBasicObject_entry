using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200275F RID: 10079
	internal enum SqlserverDatabaseReferenceType
	{
		// Token: 0x0400F7D8 RID: 63448
		EdbrtAddBrick = 59,
		// Token: 0x0400F7D9 RID: 63449
		EdbrtAutoDb = 16,
		// Token: 0x0400F7DA RID: 63450
		EdbrtAutoDbLock,
		// Token: 0x0400F7DB RID: 63451
		EdbrtAutoEnlistXactForRPC = 30,
		// Token: 0x0400F7DC RID: 63452
		EdbrtAutoOpen = 25,
		// Token: 0x0400F7DD RID: 63453
		EdbrtBackup = 20,
		// Token: 0x0400F7DE RID: 63454
		EdbrtCheckPoint = 4,
		// Token: 0x0400F7DF RID: 63455
		EdbrtCloseall = 28,
		// Token: 0x0400F7E0 RID: 63456
		EdbrtCount = 66,
		// Token: 0x0400F7E1 RID: 63457
		EdbrtCreateDB = 21,
		// Token: 0x0400F7E2 RID: 63458
		EdbrtDbccLock = 45,
		// Token: 0x0400F7E3 RID: 63459
		EdbrtDbccRecover,
		// Token: 0x0400F7E4 RID: 63460
		EdbrtDBDeAlloc = 7,
		// Token: 0x0400F7E5 RID: 63461
		EdbrtDbMgr = 34,
		// Token: 0x0400F7E6 RID: 63462
		EdbrtDbMgrAttachDB,
		// Token: 0x0400F7E7 RID: 63463
		EdbrtDbMgrChangeDBName = 40,
		// Token: 0x0400F7E8 RID: 63464
		EdbrtDbMgrChangeDBState = 43,
		// Token: 0x0400F7E9 RID: 63465
		EdbrtDbMgrCreateFile = 38,
		// Token: 0x0400F7EA RID: 63466
		EdbrtDbMgrDetachDB = 37,
		// Token: 0x0400F7EB RID: 63467
		EdbrtDbMgrDropDB = 47,
		// Token: 0x0400F7EC RID: 63468
		EdbrtDbMgrProcessTskPkt = 42,
		// Token: 0x0400F7ED RID: 63469
		EdbrtDbMgrRebuildLog = 48,
		// Token: 0x0400F7EE RID: 63470
		EdbrtDbMgrRecollateDB = 41,
		// Token: 0x0400F7EF RID: 63471
		EdbrtDbMgrShutdown = 44,
		// Token: 0x0400F7F0 RID: 63472
		EdbrtDbMgrSnapshot = 36,
		// Token: 0x0400F7F1 RID: 63473
		EdbrtDbMgrStartTmpDB = 39,
		// Token: 0x0400F7F2 RID: 63474
		EdbrtDbSetOpts = 18,
		// Token: 0x0400F7F3 RID: 63475
		EdbrtDownlevelFsGC = 24,
		// Token: 0x0400F7F4 RID: 63476
		EdbrtDownlevelFsLogTrunc = 52,
		// Token: 0x0400F7F5 RID: 63477
		EdbrtExecLevel = 15,
		// Token: 0x0400F7F6 RID: 63478
		EdbrtFederatedAGEPersist = 12,
		// Token: 0x0400F7F7 RID: 63479
		EdbrtFileTable = 61,
		// Token: 0x0400F7F8 RID: 63480
		EdbrtGhost = 6,
		// Token: 0x0400F7F9 RID: 63481
		EdbrtHadrDbMgr = 56,
		// Token: 0x0400F7FA RID: 63482
		EdbrtHobStats = 8,
		// Token: 0x0400F7FB RID: 63483
		EdbrtLckMgr = 13,
		// Token: 0x0400F7FC RID: 63484
		EdbrtLoginLogout,
		// Token: 0x0400F7FD RID: 63485
		EdbrtLogMgrTest = 55,
		// Token: 0x0400F7FE RID: 63486
		EdbrtLogshipping = 50,
		// Token: 0x0400F7FF RID: 63487
		EdbrtLPM = 62,
		// Token: 0x0400F800 RID: 63488
		EdbrtMeddata = 49,
		// Token: 0x0400F801 RID: 63489
		EdbrtMetadataDiscovery = 58,
		// Token: 0x0400F802 RID: 63490
		EdbrtOpenUnstartedDB = 33,
		// Token: 0x0400F803 RID: 63491
		EdbrtPairing = 63,
		// Token: 0x0400F804 RID: 63492
		EdbrtProducer = 27,
		// Token: 0x0400F805 RID: 63493
		EdbrtQNTest = 26,
		// Token: 0x0400F806 RID: 63494
		EdbrtReadOnlyXdes = 0,
		// Token: 0x0400F807 RID: 63495
		EdbrtReadWriteXdes,
		// Token: 0x0400F808 RID: 63496
		EdbrtRecovery = 22,
		// Token: 0x0400F809 RID: 63497
		EdbrtReencryptionScan = 11,
		// Token: 0x0400F80A RID: 63498
		EdbrtReplaceDb = 54,
		// Token: 0x0400F80B RID: 63499
		EdbrtReserveId = 60,
		// Token: 0x0400F80C RID: 63500
		EdbrtRestorFromReplica = 51,
		// Token: 0x0400F80D RID: 63501
		EdbrtRPCRowset = 5,
		// Token: 0x0400F80E RID: 63502
		EdbrtSecurity = 19,
		// Token: 0x0400F80F RID: 63503
		EdbrtSEDDL = 9,
		// Token: 0x0400F810 RID: 63504
		EdbrtSetPartition = 64,
		// Token: 0x0400F811 RID: 63505
		EdbrtSqlSrcDbMgr = 23,
		// Token: 0x0400F812 RID: 63506
		EdbrtStartup = 10,
		// Token: 0x0400F813 RID: 63507
		EdbrtSystem = 3,
		// Token: 0x0400F814 RID: 63508
		EdbrtTrackingTableCleanup = 65,
		// Token: 0x0400F815 RID: 63509
		EdbrtTransfer = 2,
		// Token: 0x0400F816 RID: 63510
		EdbrtTransientReplica = 29,
		// Token: 0x0400F817 RID: 63511
		EdbrtVirtFileStats = 31,
		// Token: 0x0400F818 RID: 63512
		EdbrtWorkfile,
		// Token: 0x0400F819 RID: 63513
		EdbrtXdesTsVerMgrUpdate = 57,
		// Token: 0x0400F81A RID: 63514
		ESSBQueueMonitor = 53
	}
}
