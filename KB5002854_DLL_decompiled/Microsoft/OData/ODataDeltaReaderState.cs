namespace Microsoft.OData;

public enum ODataDeltaReaderState
{
	Start,
	DeltaResourceSetStart,
	DeltaResourceSetEnd,
	DeltaResourceStart,
	DeltaResourceEnd,
	DeltaDeletedEntry,
	DeltaLink,
	DeltaDeletedLink,
	Exception,
	Completed,
	NestedResource
}
