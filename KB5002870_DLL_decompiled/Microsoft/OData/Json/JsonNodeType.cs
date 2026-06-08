namespace Microsoft.OData.Json;

public enum JsonNodeType
{
	None,
	StartObject,
	EndObject,
	StartArray,
	EndArray,
	Property,
	PrimitiveValue,
	EndOfInput
}
