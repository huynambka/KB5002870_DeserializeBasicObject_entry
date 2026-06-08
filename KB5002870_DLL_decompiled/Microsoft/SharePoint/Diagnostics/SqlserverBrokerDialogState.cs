namespace Microsoft.SharePoint.Diagnostics;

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
