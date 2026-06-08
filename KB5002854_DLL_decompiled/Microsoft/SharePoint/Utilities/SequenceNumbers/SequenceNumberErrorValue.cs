namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal enum SequenceNumberErrorValue
{
	Success = 0,
	SequenceUninitialized = -1,
	PersistenceTimerStopped = -2,
	DiskReadFailure = -3,
	MutexRetrievalFailure = -4,
	DiskNumberIncrementFailure = -5,
	InvalidDateRequest = -6,
	DisabledViaKillswitch = -7
}
