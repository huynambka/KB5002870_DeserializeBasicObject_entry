namespace Microsoft.SharePoint.Diagnostics;

internal enum SqlserverBrokerTransportConnectionStreamStatus
{
	None,
	Unavailable,
	Ready,
	Connecting,
	FlowControlled,
	NoRoute,
	NoMemory,
	DnsLookupFailed,
	InvalidToAddress,
	IdleClose,
	ConnectionError,
	LoginError,
	Disconnected,
	ProtocolError,
	Exception,
	ArbitrationLost,
	Shutdown,
	DNSLookpConnectedIP,
	NumStatus
}
