using System;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData.Evaluation;

internal interface IODataMetadataContext
{
	IEdmModel Model { get; }

	Uri ServiceBaseUri { get; }

	Uri MetadataDocumentUri { get; }

	ODataUri ODataUri { get; }

	ODataResourceMetadataBuilder GetResourceMetadataBuilderForReader(IODataJsonLightReaderResourceState resourceState, bool useKeyAsSegment);

	IEdmOperation[] GetBindableOperationsForType(IEdmType bindingType);

	bool OperationsBoundToStructuredTypeMustBeContainerQualified(IEdmStructuredType structuredType);
}
