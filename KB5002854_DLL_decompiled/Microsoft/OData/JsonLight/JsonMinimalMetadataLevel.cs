using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonMinimalMetadataLevel : JsonLightMetadataLevel
{
	internal override ODataContextUrlLevel ContextUrlLevel => ODataContextUrlLevel.OnDemand;

	internal override JsonLightTypeNameOracle GetTypeNameOracle()
	{
		return new JsonMinimalMetadataTypeNameOracle();
	}

	internal override ODataResourceMetadataBuilder CreateResourceMetadataBuilder(ODataResource resource, IODataResourceTypeContext typeContext, ODataResourceSerializationInfo serializationInfo, IEdmStructuredType actualResourceType, SelectedPropertiesNode selectedProperties, bool isResponse, bool keyAsSegment, ODataUri odataUri)
	{
		return null;
	}

	internal override void InjectMetadataBuilder(ODataResource resource, ODataResourceMetadataBuilder builder)
	{
	}
}
