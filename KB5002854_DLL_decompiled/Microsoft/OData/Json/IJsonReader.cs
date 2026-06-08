namespace Microsoft.OData.Json;

public interface IJsonReader
{
	object Value { get; }

	JsonNodeType NodeType { get; }

	bool IsIeee754Compatible { get; }

	bool Read();
}
