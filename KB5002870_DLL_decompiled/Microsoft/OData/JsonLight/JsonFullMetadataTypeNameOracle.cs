using Microsoft.OData.Edm;
using Microsoft.OData.Json;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonFullMetadataTypeNameOracle : JsonLightTypeNameOracle
{
	internal override string GetResourceSetTypeNameForForWriting(string expectedResourceTypeName, ODataResourceSet resourceSet, bool isUndeclared)
	{
		if (resourceSet.TypeAnnotation != null)
		{
			return resourceSet.TypeAnnotation.TypeName;
		}
		if (isUndeclared)
		{
			return resourceSet.TypeName;
		}
		return null;
	}

	internal override string GetResourceTypeNameForWriting(string expectedTypeName, ODataResource resource, bool isUndeclared = false)
	{
		if (resource.TypeAnnotation != null)
		{
			return resource.TypeAnnotation.TypeName;
		}
		return resource.TypeName;
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty)
	{
		if (TypeNameOracle.TryGetTypeNameFromAnnotation(value, out var propertyName))
		{
			return propertyName;
		}
		if (typeReferenceFromValue != null && EdmTypeSemantics.IsPrimitive(typeReferenceFromValue) && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, EdmTypeSemantics.AsPrimitive(typeReferenceFromValue)))
		{
			return null;
		}
		return TypeNameOracle.GetTypeNameFromValue(value);
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, PropertySerializationInfo propertyInfo, bool isOpenProperty)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		PropertyValueTypeInfo valueType = propertyInfo.ValueType;
		if (TypeNameOracle.TryGetTypeNameFromAnnotation(value, out var propertyName))
		{
			return propertyName;
		}
		if (valueType.TypeReference != null && valueType.IsPrimitive && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, valueType.PrimitiveTypeKind))
		{
			return null;
		}
		return TypeNameOracle.GetTypeNameFromValue(value);
	}
}
