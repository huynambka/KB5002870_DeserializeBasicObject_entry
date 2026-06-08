namespace Microsoft.OData;

public enum ODataReaderState
{
	Start,
	ResourceSetStart,
	ResourceSetEnd,
	ResourceStart,
	ResourceEnd,
	NestedResourceInfoStart,
	NestedResourceInfoEnd,
	EntityReferenceLink,
	Exception,
	Completed
}
