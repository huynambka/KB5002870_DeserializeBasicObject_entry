namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerDialogState
{
	STARTEDINBOUND,
	STARTEDOUTBOUND,
	CONVERSING,
	DISCONNECTEDINBOUND,
	ERROR,
	DISCONNECTOUTBOUND,
	CLOSED
}
