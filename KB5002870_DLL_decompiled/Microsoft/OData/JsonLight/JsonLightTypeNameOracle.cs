using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal abstract class JsonLightTypeNameOracle : TypeNameOracle
{
	internal abstract string GetResourceSetTypeNameForForWriting(string expectedResourceTypeName, ODataResourceSet resourceSet, bool isUndeclared);

	internal abstract string GetResourceTypeNameForWriting(string expectedTypeName, ODataResource resource, bool isUndeclared);

	internal abstract string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty);

	internal abstract string GetValueTypeNameForWriting(ODataValue value, PropertySerializationInfo propertyInfo, bool isOpenProperty);
}
