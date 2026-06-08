using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019DC RID: 6620
	internal enum SqlTraceEvents
	{
		// Token: 0x0400AA95 RID: 43669
		NonEvent,
		// Token: 0x0400AA96 RID: 43670
		RPCCompleted = 10,
		// Token: 0x0400AA97 RID: 43671
		RPCStarting,
		// Token: 0x0400AA98 RID: 43672
		SqlBatchCompleted,
		// Token: 0x0400AA99 RID: 43673
		SqlBatchStarting,
		// Token: 0x0400AA9A RID: 43674
		Login,
		// Token: 0x0400AA9B RID: 43675
		Logout,
		// Token: 0x0400AA9C RID: 43676
		Attention,
		// Token: 0x0400AA9D RID: 43677
		ExistingConnection,
		// Token: 0x0400AA9E RID: 43678
		ServiceControl,
		// Token: 0x0400AA9F RID: 43679
		DTCTransaction,
		// Token: 0x0400AAA0 RID: 43680
		LoginFailed,
		// Token: 0x0400AAA1 RID: 43681
		EventLog,
		// Token: 0x0400AAA2 RID: 43682
		ErrorLog,
		// Token: 0x0400AAA3 RID: 43683
		LockReleased,
		// Token: 0x0400AAA4 RID: 43684
		LockAcquired,
		// Token: 0x0400AAA5 RID: 43685
		LockDeadlock,
		// Token: 0x0400AAA6 RID: 43686
		LockCancel,
		// Token: 0x0400AAA7 RID: 43687
		LockTimeout,
		// Token: 0x0400AAA8 RID: 43688
		DOPEvent,
		// Token: 0x0400AAA9 RID: 43689
		Exception = 33,
		// Token: 0x0400AAAA RID: 43690
		SPCacheMiss,
		// Token: 0x0400AAAB RID: 43691
		SPCacheInsert,
		// Token: 0x0400AAAC RID: 43692
		SPCacheRemove,
		// Token: 0x0400AAAD RID: 43693
		SPRecompile,
		// Token: 0x0400AAAE RID: 43694
		SPCacheHit,
		// Token: 0x0400AAAF RID: 43695
		SPExecContextHit,
		// Token: 0x0400AAB0 RID: 43696
		SqlStmtStarting,
		// Token: 0x0400AAB1 RID: 43697
		SqlStmtCompleted,
		// Token: 0x0400AAB2 RID: 43698
		SPStarting,
		// Token: 0x0400AAB3 RID: 43699
		SPCompleted,
		// Token: 0x0400AAB4 RID: 43700
		SPStmtStarting,
		// Token: 0x0400AAB5 RID: 43701
		SPStmtCompleted,
		// Token: 0x0400AAB6 RID: 43702
		ObjectCreated,
		// Token: 0x0400AAB7 RID: 43703
		ObjectDeleted,
		// Token: 0x0400AAB8 RID: 43704
		SqlTransaction = 50,
		// Token: 0x0400AAB9 RID: 43705
		ScanStarted,
		// Token: 0x0400AABA RID: 43706
		ScanStopped,
		// Token: 0x0400AABB RID: 43707
		CursorOpen,
		// Token: 0x0400AABC RID: 43708
		TransactionLog,
		// Token: 0x0400AABD RID: 43709
		HashWarning,
		// Token: 0x0400AABE RID: 43710
		AutoUpdateStats = 58,
		// Token: 0x0400AABF RID: 43711
		LockDeadlockChain,
		// Token: 0x0400AAC0 RID: 43712
		LockEscalation,
		// Token: 0x0400AAC1 RID: 43713
		OleDBErrors,
		// Token: 0x0400AAC2 RID: 43714
		ExecutionWarnings = 67,
		// Token: 0x0400AAC3 RID: 43715
		ExecutionPlan,
		// Token: 0x0400AAC4 RID: 43716
		SortWarnings,
		// Token: 0x0400AAC5 RID: 43717
		CursorPrepare,
		// Token: 0x0400AAC6 RID: 43718
		PrepareSql,
		// Token: 0x0400AAC7 RID: 43719
		ExecPreparedSql,
		// Token: 0x0400AAC8 RID: 43720
		UnprepareSql,
		// Token: 0x0400AAC9 RID: 43721
		CursorExecute,
		// Token: 0x0400AACA RID: 43722
		CursorRecompile,
		// Token: 0x0400AACB RID: 43723
		CursorImplicitConversion,
		// Token: 0x0400AACC RID: 43724
		CursorUnprepare,
		// Token: 0x0400AACD RID: 43725
		CursorClose,
		// Token: 0x0400AACE RID: 43726
		MissingColumnStatistics,
		// Token: 0x0400AACF RID: 43727
		MissingJoinPredicate,
		// Token: 0x0400AAD0 RID: 43728
		ServerMemoryChange,
		// Token: 0x0400AAD1 RID: 43729
		User82,
		// Token: 0x0400AAD2 RID: 43730
		User83,
		// Token: 0x0400AAD3 RID: 43731
		User84,
		// Token: 0x0400AAD4 RID: 43732
		User85,
		// Token: 0x0400AAD5 RID: 43733
		User86,
		// Token: 0x0400AAD6 RID: 43734
		User87,
		// Token: 0x0400AAD7 RID: 43735
		User88,
		// Token: 0x0400AAD8 RID: 43736
		User89,
		// Token: 0x0400AAD9 RID: 43737
		User90,
		// Token: 0x0400AADA RID: 43738
		User91,
		// Token: 0x0400AADB RID: 43739
		DataFileAutoGrow,
		// Token: 0x0400AADC RID: 43740
		LogFileAutoGrow,
		// Token: 0x0400AADD RID: 43741
		DataFileAutoShrink,
		// Token: 0x0400AADE RID: 43742
		LogFileAutoShrink,
		// Token: 0x0400AADF RID: 43743
		ShowPlanText,
		// Token: 0x0400AAE0 RID: 43744
		ShowPlanAll,
		// Token: 0x0400AAE1 RID: 43745
		ShowPlanStatistics,
		// Token: 0x0400AAE2 RID: 43746
		RPCOutputParameter = 100,
		// Token: 0x0400AAE3 RID: 43747
		AuditStatementGDR = 102,
		// Token: 0x0400AAE4 RID: 43748
		AuditObjectGDR,
		// Token: 0x0400AAE5 RID: 43749
		AuditAddDropLogin,
		// Token: 0x0400AAE6 RID: 43750
		AuditLoginGDR,
		// Token: 0x0400AAE7 RID: 43751
		AuditLoginChangeProperty,
		// Token: 0x0400AAE8 RID: 43752
		AuditLoginChangePassword,
		// Token: 0x0400AAE9 RID: 43753
		AuditAddLoginToServerRole,
		// Token: 0x0400AAEA RID: 43754
		AuditAddDBUser,
		// Token: 0x0400AAEB RID: 43755
		AuditAddMemberToDB,
		// Token: 0x0400AAEC RID: 43756
		AuditAddDropRole,
		// Token: 0x0400AAED RID: 43757
		AppRolePassChange,
		// Token: 0x0400AAEE RID: 43758
		AuditStatementPermission,
		// Token: 0x0400AAEF RID: 43759
		AuditObjectPermission,
		// Token: 0x0400AAF0 RID: 43760
		AuditBackupRestore,
		// Token: 0x0400AAF1 RID: 43761
		AuditDBCC,
		// Token: 0x0400AAF2 RID: 43762
		AuditChangeAudit,
		// Token: 0x0400AAF3 RID: 43763
		AuditObjectDerivedPermission,
		// Token: 0x0400AAF4 RID: 43764
		SqlTraceSummaryEvent,
		// Token: 0x0400AAF5 RID: 43765
		ShowPlanXML = 122,
		// Token: 0x0400AAF6 RID: 43766
		BlockedProcessReport = 137,
		// Token: 0x0400AAF7 RID: 43767
		DeadlockGraphEvent = 148
	}
}
