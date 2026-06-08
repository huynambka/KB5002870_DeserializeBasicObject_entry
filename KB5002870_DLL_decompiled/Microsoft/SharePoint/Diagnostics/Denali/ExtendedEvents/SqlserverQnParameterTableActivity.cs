namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverQnParameterTableActivity
{
	TableCreated = 1,
	TableDropAttempt,
	TableDropAttemptFailed,
	TableDropped,
	TablePinned,
	TableUnpinned,
	SubscriptionCountIncremented,
	SubscriptionCountDecremented,
	UsageCounterReset,
	SubscriptionCleanupTaskStarted,
	SubscriptionCleanupTaskFinished
}
