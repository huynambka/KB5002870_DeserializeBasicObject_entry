namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionRecvOperation
{
	DelimitMessage = 3,
	DispatchBegin = 4,
	DispatchEnd = 5,
	ProcessRecv = 2,
	RecvBegin = 0,
	RecvComplete = 1
}
