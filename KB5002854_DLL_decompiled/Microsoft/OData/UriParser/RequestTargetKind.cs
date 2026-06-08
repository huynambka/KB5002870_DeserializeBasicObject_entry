namespace Microsoft.OData.UriParser;

internal enum RequestTargetKind
{
	Nothing,
	ServiceDirectory,
	Resource,
	Primitive,
	PrimitiveValue,
	Enum,
	EnumValue,
	Metadata,
	VoidOperation,
	Batch,
	Dynamic,
	DynamicValue,
	MediaResource,
	Collection
}
