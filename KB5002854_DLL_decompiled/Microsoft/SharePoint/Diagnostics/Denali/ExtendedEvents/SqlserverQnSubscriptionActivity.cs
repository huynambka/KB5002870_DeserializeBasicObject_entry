namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverQnSubscriptionActivity
{
	SubscriptionRegistered = 1,
	SubscriptionRewound,
	NotificationSent,
	NotificationFailedBrokerError,
	NotificationFailedNonBrokerError,
	BrokerErrorIntercepted,
	SubscriptionDeletionAttempt,
	SubscriptionDeletionFailed,
	SubscriptionDeleted
}
