using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200280B RID: 10251
	internal enum UcsTaskIdempotentType
	{
		// Token: 0x04010151 RID: 65873
		ActivationScheduler = 13,
		// Token: 0x04010152 RID: 65874
		AsyncDialogError = 7,
		// Token: 0x04010153 RID: 65875
		BrokerInitializer = 11,
		// Token: 0x04010154 RID: 65876
		ConnectionAccept = 5,
		// Token: 0x04010155 RID: 65877
		ConnectionConnect = 4,
		// Token: 0x04010156 RID: 65878
		ConnectionReceive = 1,
		// Token: 0x04010157 RID: 65879
		ConnectionSend,
		// Token: 0x04010158 RID: 65880
		ConnectionSendCompletionCleanup,
		// Token: 0x04010159 RID: 65881
		Count = 20,
		// Token: 0x0401015A RID: 65882
		DialogTimerEvent = 6,
		// Token: 0x0401015B RID: 65883
		HadrFsFileReader = 16,
		// Token: 0x0401015C RID: 65884
		HadrFsFileWriter,
		// Token: 0x0401015D RID: 65885
		HadrFsMsgReceiver = 19,
		// Token: 0x0401015E RID: 65886
		HadrFsMsgSender = 18,
		// Token: 0x0401015F RID: 65887
		MessageDispatcher = 12,
		// Token: 0x04010160 RID: 65888
		None = 0,
		// Token: 0x04010161 RID: 65889
		QueueActivityCheck = 14,
		// Token: 0x04010162 RID: 65890
		RollbackHandler = 10,
		// Token: 0x04010163 RID: 65891
		Transmission = 8,
		// Token: 0x04010164 RID: 65892
		UnitTest = 15,
		// Token: 0x04010165 RID: 65893
		XmitQueueDeferredDelete = 9
	}
}
