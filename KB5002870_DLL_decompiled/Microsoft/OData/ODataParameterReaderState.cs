namespace Microsoft.OData;

public enum ODataParameterReaderState
{
	Start,
	Value,
	Collection,
	Exception,
	Completed,
	Resource,
	ResourceSet
}
