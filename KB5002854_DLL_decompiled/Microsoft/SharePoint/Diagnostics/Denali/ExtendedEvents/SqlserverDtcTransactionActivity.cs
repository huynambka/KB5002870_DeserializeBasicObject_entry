namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverDtcTransactionActivity
{
	GetAddress = 0,
	PropagateTransaction = 1,
	DoWork = 2,
	CloseConnection = 3,
	SessionHasNotParticipatedInaDTCTransaction = 4,
	IDLE = 5,
	CreatingaNewDTCTransaction = 6,
	EnlistingInaDTCTransaction = 7,
	DTCTransactionActive = 8,
	InternalCommit = 9,
	InternalAbort = 10,
	InternalAsynchronousAbort = 11,
	ImportedTransactionActive = 12,
	PrepareInitialize = 13,
	PreparingTransaction = 14,
	TransactionIsPrepared = 15,
	TransactionIsAborting = 16,
	TransactionIsCommitting = 17,
	AsynchronousAbort = 18,
	DisasterDetected = 19,
	AbortDrain = 20,
	AsynchronousAbortComplete = 21,
	TMFailedWhileInPreparedState = 22,
	Unknown = 25
}
