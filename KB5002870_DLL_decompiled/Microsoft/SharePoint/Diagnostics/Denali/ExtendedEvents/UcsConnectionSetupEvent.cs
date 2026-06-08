namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionSetupEvent
{
	Accepted = 6,
	AsyncConnect = 1,
	Closed = 8,
	Closing = 7,
	Connected = 5,
	ConnectFailed = 4,
	Connecting = 3,
	ConnectRequest = 0,
	DnsLookup = 2,
	RecvError = 9,
	SendError = 10
}
