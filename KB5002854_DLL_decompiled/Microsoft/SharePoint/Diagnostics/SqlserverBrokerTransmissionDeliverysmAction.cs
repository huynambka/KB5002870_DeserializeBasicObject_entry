namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmissionDeliverysmAction
{
	NullAction,
	CancelDeliveryTimer,
	SetDeliveryTimer,
	EnterResending,
	LeaveResending,
	SendMessages,
	SentMessages,
	SendAck,
	ResetSendInformation,
	CheckForIdle,
	ProcessSendError,
	ResetSendErrors,
	DialogEndpointDeleted,
	IncrementResendCount,
	CheckForDeletedEndpoint,
	MaxAction
}
