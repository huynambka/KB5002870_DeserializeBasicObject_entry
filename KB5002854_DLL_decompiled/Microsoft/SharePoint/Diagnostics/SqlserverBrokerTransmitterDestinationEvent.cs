namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmitterDestinationEvent
{
	Subscribe,
	Unsubscribe,
	Process,
	Processed,
	Unsuppress,
	TransportReady,
	TransportFlowControl,
	TransportDisconnect
}
