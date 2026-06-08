namespace Microsoft.OData;

public enum ODataPayloadKind
{
	ResourceSet = 0,
	Resource = 1,
	Property = 2,
	EntityReferenceLink = 3,
	EntityReferenceLinks = 4,
	Value = 5,
	BinaryValue = 6,
	Collection = 7,
	ServiceDocument = 8,
	MetadataDocument = 9,
	Error = 10,
	Batch = 11,
	Parameter = 12,
	IndividualProperty = 13,
	Delta = 14,
	Asynchronous = 15,
	Unsupported = int.MaxValue
}
