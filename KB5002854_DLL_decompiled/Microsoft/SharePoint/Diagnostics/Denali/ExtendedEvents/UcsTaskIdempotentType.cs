namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsTaskIdempotentType
{
	ActivationScheduler = 13,
	AsyncDialogError = 7,
	BrokerInitializer = 11,
	ConnectionAccept = 5,
	ConnectionConnect = 4,
	ConnectionReceive = 1,
	ConnectionSend = 2,
	ConnectionSendCompletionCleanup = 3,
	Count = 20,
	DialogTimerEvent = 6,
	HadrFsFileReader = 16,
	HadrFsFileWriter = 17,
	HadrFsMsgReceiver = 19,
	HadrFsMsgSender = 18,
	MessageDispatcher = 12,
	None = 0,
	QueueActivityCheck = 14,
	RollbackHandler = 10,
	Transmission = 8,
	UnitTest = 15,
	XmitQueueDeferredDelete = 9
}
