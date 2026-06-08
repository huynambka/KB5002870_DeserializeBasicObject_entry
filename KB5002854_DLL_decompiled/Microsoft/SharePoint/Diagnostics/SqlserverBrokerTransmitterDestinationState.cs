namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmitterDestinationState
{
	NoConnectionHasSubscription,
	NoConnectionNoSubscriptionUnsubscribe,
	NotReadyHasSubscription,
	NotReadyNoSubscription,
	ReadyHasSubscription,
	ReadyNoSubscription,
	SuppressHasSubscription,
	SuppressNoSubscription,
	ProcessingWaitingSubscription,
	SuppressedDuringProcessingHasSubscription,
	SuppressedDuringProcessingNoSubscription,
	NoConnectionWaitHasSubscription,
	NoConnectionWaitNoSubscription,
	NotReadyWaitHasSubscription,
	NotReadyWaitNoSubscription,
	ReadyWaitHasSubscription,
	ReadyWaitNoSubscription,
	MaxValidStates,
	Error,
	Ignore
}
