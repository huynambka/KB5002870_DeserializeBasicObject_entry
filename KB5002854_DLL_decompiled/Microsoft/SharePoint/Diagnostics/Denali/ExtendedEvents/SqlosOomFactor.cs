namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlosOomFactor
{
	AllocationPotential = 1,
	BlockAllocator = 2,
	BufAllocator = 9,
	EmergencyAllocator = 6,
	EscapeTimeout = 3,
	FailFast = 4,
	Fragment = 11,
	InitDescriptor = 12,
	MemoryPool = 5,
	QueryMemQueue = 10,
	Simulated = 8,
	Undefined = 0,
	VirtualAlloc = 7
}
