namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransmissionObjectState
{
	None,
	InitializeException,
	Active,
	Shutdown,
	Defunct,
	xNumTransmissionObjectState
}
