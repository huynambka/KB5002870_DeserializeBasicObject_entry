namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsTransmitterDestinationState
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
