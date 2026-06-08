namespace Microsoft.OData;

public enum ODataCollectionReaderState
{
	Start,
	CollectionStart,
	Value,
	CollectionEnd,
	Exception,
	Completed
}
