namespace Microsoft.OData;

internal enum ODataDeltaKind
{
	None,
	ResourceSet,
	Resource,
	DeletedEntry,
	Link,
	DeletedLink
}
