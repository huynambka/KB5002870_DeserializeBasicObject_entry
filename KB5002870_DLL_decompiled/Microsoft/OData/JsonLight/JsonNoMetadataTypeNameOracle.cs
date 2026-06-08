using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonNoMetadataTypeNameOracle : JsonLightTypeNameOracle
{
	internal override string GetResourceSetTypeNameForForWriting(string expectedResourceTypeName, ODataResourceSet resourceSet, bool isUndeclared)
	{
		return null;
	}

	internal override string GetResourceTypeNameForWriting(string expectedTypeName, ODataResource resource, bool isUndeclared = false)
	{
		return null;
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty)
	{
		return null;
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, PropertySerializationInfo propertyInfo, bool isOpenProperty)
	{
		return null;
	}
}
