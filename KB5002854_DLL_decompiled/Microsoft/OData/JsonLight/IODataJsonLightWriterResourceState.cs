using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal interface IODataJsonLightWriterResourceState
{
	ODataResource Resource { get; }

	IEdmStructuredType ResourceType { get; }

	IEdmStructuredType ResourceTypeFromMetadata { get; }

	ODataResourceSerializationInfo SerializationInfo { get; }

	bool IsUndeclared { get; }

	bool EditLinkWritten { get; set; }

	bool ReadLinkWritten { get; set; }

	bool MediaEditLinkWritten { get; set; }

	bool MediaReadLinkWritten { get; set; }

	bool MediaContentTypeWritten { get; set; }

	bool MediaETagWritten { get; set; }

	ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse);
}
