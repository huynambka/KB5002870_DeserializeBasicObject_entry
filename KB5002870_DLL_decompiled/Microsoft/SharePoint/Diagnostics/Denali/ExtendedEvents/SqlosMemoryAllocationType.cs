namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlosMemoryAllocationType
{
	VirtualReserve,
	VirtualCommit,
	PageAllocation,
	ReservedPageAllocation,
	BufferAllocation
}
