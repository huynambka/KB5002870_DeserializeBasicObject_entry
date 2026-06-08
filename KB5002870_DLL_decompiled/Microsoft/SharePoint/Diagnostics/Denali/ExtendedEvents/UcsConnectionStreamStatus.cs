namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionStreamStatus
{
	ArbitrationLost = 15,
	Connecting = 3,
	ConnectionError = 10,
	Disconnected = 12,
	DNSLookpConnectedIP = 17,
	DnsLookupFailed = 7,
	Exception = 14,
	FlowControlled = 4,
	IdleClose = 9,
	InvalidToAddress = 8,
	LoginError = 11,
	NoMemory = 6,
	None = 0,
	NoRoute = 5,
	NumStatus = 18,
	ProtocolError = 13,
	Ready = 2,
	Shutdown = 16,
	Unavailable = 1
}
