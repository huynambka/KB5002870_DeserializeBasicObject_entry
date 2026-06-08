using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonNoMetadataLevel : JsonLightMetadataLevel
{
	internal override ODataContextUrlLevel ContextUrlLevel => ODataContextUrlLevel.None;

	internal override JsonLightTypeNameOracle GetTypeNameOracle()
	{
		return new JsonNoMetadataTypeNameOracle();
	}

	internal override ODataResourceMetadataBuilder CreateResourceMetadataBuilder(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo, IEdmStructuredType actualResourceType, SelectedPropertiesNode selectedProperties, bool isResponse, bool keyAsSegment, ODataUri odataUri)
	{
		return ODataResourceMetadataBuilder.Null;
	}
}
