using System;
using System.Collections.Generic;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData.JsonLight;

internal abstract class JsonLightMetadataLevel
{
	internal abstract ODataContextUrlLevel ContextUrlLevel { get; }

	internal static JsonLightMetadataLevel Create(ODataMediaType mediaType, Uri metadataDocumentUri, IEdmModel model, bool writingResponse)
	{
		if (writingResponse && mediaType.Parameters != null)
		{
			foreach (KeyValuePair<string, string> parameter in mediaType.Parameters)
			{
				if (HttpUtils.CompareMediaTypeParameterNames(parameter.Key, "odata.metadata"))
				{
					if (string.Compare(parameter.Value, "minimal", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new JsonMinimalMetadataLevel();
					}
					if (string.Compare(parameter.Value, "full", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new JsonFullMetadataLevel(metadataDocumentUri, model);
					}
					if (string.Compare(parameter.Value, "none", StringComparison.OrdinalIgnoreCase) == 0)
					{
						return new JsonNoMetadataLevel();
					}
				}
			}
		}
		return new JsonMinimalMetadataLevel();
	}

	internal abstract JsonLightTypeNameOracle GetTypeNameOracle();

	internal abstract ODataResourceMetadataBuilder CreateResourceMetadataBuilder(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo, IEdmStructuredType actualResourceType, SelectedPropertiesNode selectedProperties, bool isResponse, bool keyAsSegment, ODataUri odataUri);

	internal virtual void InjectMetadataBuilder(ODataResource resource, ODataResourceMetadataBuilder builder)
	{
		resource.MetadataBuilder = builder;
	}
}
