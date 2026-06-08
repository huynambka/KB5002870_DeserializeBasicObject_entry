using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002A8C RID: 10892
	internal enum SqlserverBrokerTaskIdempotentType
	{
		// Token: 0x0401123B RID: 70203
		None,
		// Token: 0x0401123C RID: 70204
		ConnectionReceive,
		// Token: 0x0401123D RID: 70205
		ConnectionSend,
		// Token: 0x0401123E RID: 70206
		ConnectionSendCompletionCleanup,
		// Token: 0x0401123F RID: 70207
		ConnectionConnect,
		// Token: 0x04011240 RID: 70208
		DialogTimerEvent,
		// Token: 0x04011241 RID: 70209
		AsyncDialogError,
		// Token: 0x04011242 RID: 70210
		Transmission,
		// Token: 0x04011243 RID: 70211
		XmitQueueDeferredDelete,
		// Token: 0x04011244 RID: 70212
		RollbackHandler,
		// Token: 0x04011245 RID: 70213
		BrokerInitializer,
		// Token: 0x04011246 RID: 70214
		MessageDispatcher,
		// Token: 0x04011247 RID: 70215
		ActivationScheduler,
		// Token: 0x04011248 RID: 70216
		UnitTest,
		// Token: 0x04011249 RID: 70217
		xNumIdempotentTask
	}
}
