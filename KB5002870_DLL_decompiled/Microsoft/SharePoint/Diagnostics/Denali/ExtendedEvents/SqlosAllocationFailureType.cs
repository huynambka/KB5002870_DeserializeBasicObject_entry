namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlosAllocationFailureType
{
	BUFFERALLOCATION = 4,
	LAST = 6,
	PAGEALLOCATION = 2,
	PAGERESERVATION = 5,
	RESERVEDPAGEALLOCATION = 3,
	VIRTUALCOMMIT = 1,
	VIRTUALRESERVE = 0
}
