using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200276B RID: 10091
	internal enum SqlserverDtcTransactionActivity
	{
		// Token: 0x0400F874 RID: 63604
		GetAddress,
		// Token: 0x0400F875 RID: 63605
		PropagateTransaction,
		// Token: 0x0400F876 RID: 63606
		DoWork,
		// Token: 0x0400F877 RID: 63607
		CloseConnection,
		// Token: 0x0400F878 RID: 63608
		SessionHasNotParticipatedInaDTCTransaction,
		// Token: 0x0400F879 RID: 63609
		IDLE,
		// Token: 0x0400F87A RID: 63610
		CreatingaNewDTCTransaction,
		// Token: 0x0400F87B RID: 63611
		EnlistingInaDTCTransaction,
		// Token: 0x0400F87C RID: 63612
		DTCTransactionActive,
		// Token: 0x0400F87D RID: 63613
		InternalCommit,
		// Token: 0x0400F87E RID: 63614
		InternalAbort,
		// Token: 0x0400F87F RID: 63615
		InternalAsynchronousAbort,
		// Token: 0x0400F880 RID: 63616
		ImportedTransactionActive,
		// Token: 0x0400F881 RID: 63617
		PrepareInitialize,
		// Token: 0x0400F882 RID: 63618
		PreparingTransaction,
		// Token: 0x0400F883 RID: 63619
		TransactionIsPrepared,
		// Token: 0x0400F884 RID: 63620
		TransactionIsAborting,
		// Token: 0x0400F885 RID: 63621
		TransactionIsCommitting,
		// Token: 0x0400F886 RID: 63622
		AsynchronousAbort,
		// Token: 0x0400F887 RID: 63623
		DisasterDetected,
		// Token: 0x0400F888 RID: 63624
		AbortDrain,
		// Token: 0x0400F889 RID: 63625
		AsynchronousAbortComplete,
		// Token: 0x0400F88A RID: 63626
		TMFailedWhileInPreparedState,
		// Token: 0x0400F88B RID: 63627
		Unknown = 25
	}
}
