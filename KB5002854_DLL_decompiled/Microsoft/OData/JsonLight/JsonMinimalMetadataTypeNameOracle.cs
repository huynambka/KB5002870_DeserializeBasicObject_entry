using Microsoft.OData.Edm;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class JsonMinimalMetadataTypeNameOracle : JsonLightTypeNameOracle
{
	internal override string GetResourceSetTypeNameForForWriting(string expectedResourceTypeName, ODataResourceSet resourceSet, bool isUndeclared)
	{
		if (resourceSet.TypeAnnotation != null)
		{
			return resourceSet.TypeAnnotation.TypeName;
		}
		string text = ((expectedResourceTypeName == null) ? null : EdmLibraryExtensions.GetCollectionTypeName(expectedResourceTypeName));
		if (text != resourceSet.TypeName || isUndeclared)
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
		string typeName = resource.TypeName;
		if (expectedTypeName != typeName || isUndeclared)
		{
			return typeName;
		}
		return null;
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, bool isOpenProperty)
	{
		string text = null;
		if (TypeNameOracle.TryGetTypeNameFromAnnotation(value, out var propertyName))
		{
			return propertyName;
		}
		if (typeReferenceFromValue != null)
		{
			text = ExtensionMethods.FullName(typeReferenceFromValue);
			if (typeReferenceFromMetadata != null && ExtensionMethods.FullTypeName(EdmTypeSemantics.AsActualType(typeReferenceFromMetadata.Definition)) != text)
			{
				return text;
			}
			if (EdmTypeSemantics.IsPrimitive(typeReferenceFromValue) && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, EdmTypeSemantics.AsPrimitive(typeReferenceFromValue)))
			{
				return null;
			}
			if (typeReferenceFromMetadata == null && EdmTypeSemantics.IsComplex(typeReferenceFromValue) && ((IEdmStructuredType)ExtensionMethods.ComplexDefinition((IEdmComplexTypeReference)(object)((typeReferenceFromValue is IEdmComplexTypeReference) ? typeReferenceFromValue : null))).BaseType != null)
			{
				return text;
			}
		}
		if (!isOpenProperty)
		{
			return null;
		}
		if (text == null)
		{
			return TypeNameOracle.GetTypeNameFromValue(value);
		}
		return text;
	}

	internal override string GetValueTypeNameForWriting(ODataValue value, PropertySerializationInfo propertyInfo, bool isOpenProperty)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		PropertyValueTypeInfo valueType = propertyInfo.ValueType;
		PropertyMetadataTypeInfo metadataType = propertyInfo.MetadataType;
		if (TypeNameOracle.TryGetTypeNameFromAnnotation(value, out var propertyName))
		{
			return propertyName;
		}
		if (valueType.TypeReference != null)
		{
			text = valueType.FullName;
			if (metadataType.TypeReference != null && metadataType.FullName != text)
			{
				return text;
			}
			if (valueType.IsPrimitive && JsonSharedUtils.ValueTypeMatchesJsonType((ODataPrimitiveValue)value, valueType.PrimitiveTypeKind))
			{
				return null;
			}
			if (metadataType.TypeReference == null && valueType.IsComplex && ((IEdmStructuredType)ExtensionMethods.ComplexDefinition((IEdmComplexTypeReference)/*isinst with value type is only supported in some contexts*/)).BaseType != null)
			{
				return text;
			}
		}
		if (!isOpenProperty)
		{
			return null;
		}
		if (text == null)
		{
			return TypeNameOracle.GetTypeNameFromValue(value);
		}
		return text;
	}
}
