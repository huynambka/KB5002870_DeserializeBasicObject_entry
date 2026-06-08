namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsTransmitterDestinationEvent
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
