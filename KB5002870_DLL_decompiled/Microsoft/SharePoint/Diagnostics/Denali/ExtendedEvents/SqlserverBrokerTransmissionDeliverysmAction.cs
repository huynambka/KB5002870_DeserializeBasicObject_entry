namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerTransmissionDeliverysmAction
{
	CancelDeliveryTimer = 1,
	CheckForDeletedEndpoint = 14,
	CheckForIdle = 9,
	DialogEndpointDeleted = 12,
	EnterResending = 3,
	IncrementResendCount = 13,
	LeaveResending = 4,
	MaxAction = 15,
	NullAction = 0,
	ProcessSendError = 10,
	ResetSendErrors = 11,
	ResetSendInformation = 8,
	SendAck = 7,
	SendMessages = 5,
	SentMessages = 6,
	SetDeliveryTimer = 2
}
