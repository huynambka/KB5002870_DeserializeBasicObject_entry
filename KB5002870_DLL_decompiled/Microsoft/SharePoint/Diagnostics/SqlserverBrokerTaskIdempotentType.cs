namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTaskIdempotentType
{
	None,
	ConnectionReceive,
	ConnectionSend,
	ConnectionSendCompletionCleanup,
	ConnectionConnect,
	DialogTimerEvent,
	AsyncDialogError,
	Transmission,
	XmitQueueDeferredDelete,
	RollbackHandler,
	BrokerInitializer,
	MessageDispatcher,
	ActivationScheduler,
	UnitTest,
	xNumIdempotentTask
}
