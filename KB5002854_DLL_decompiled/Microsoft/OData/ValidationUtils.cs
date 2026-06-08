using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class ValidationUtils
{
	private const int MaxBoundaryLength = 70;

	internal static readonly char[] InvalidCharactersInPropertyNames = new char[3] { ':', '.', '@' };

	internal static void ValidateOpenPropertyValue(string propertyName, object value)
	{
		if (value is ODataStreamReferenceValue)
		{
			throw new ODataException(Strings.ValidationUtils_OpenStreamProperty(propertyName));
		}
	}

	internal static void ValidateValueTypeKind(EdmTypeKind typeKind, string typeName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((int)typeKind != 1 && (int)typeKind != 6 && (int)typeKind != 4 && (int)typeKind != 8)
		{
			throw new ODataException(Strings.ValidationUtils_IncorrectValueTypeKind(typeName, ((object)typeKind).ToString()));
		}
	}

	internal static string ValidateCollectionTypeName(string collectionTypeName)
	{
		string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(collectionTypeName);
		if (collectionItemTypeName == null)
		{
			throw new ODataException(Strings.ValidationUtils_InvalidCollectionTypeName(collectionTypeName));
		}
		return collectionItemTypeName;
	}

	internal static void ValidateEntityTypeIsAssignable(IEdmEntityTypeReference expectedEntityTypeReference, IEdmEntityTypeReference payloadEntityTypeReference)
	{
		if (!((IEdmStructuredType)(object)ExtensionMethods.EntityDefinition(expectedEntityTypeReference)).IsAssignableFrom((IEdmStructuredType)(object)ExtensionMethods.EntityDefinition(payloadEntityTypeReference)))
		{
			throw new ODataException(Strings.ValidationUtils_ResourceTypeNotAssignableToExpectedType(ExtensionMethods.FullName((IEdmTypeReference)(object)payloadEntityTypeReference), ExtensionMethods.FullName((IEdmTypeReference)(object)expectedEntityTypeReference)));
		}
	}

	internal static void ValidateComplexTypeIsAssignable(IEdmComplexType expectedComplexType, IEdmComplexType payloadComplexType)
	{
		if (!((IEdmStructuredType)(object)expectedComplexType).IsAssignableFrom((IEdmStructuredType)(object)payloadComplexType))
		{
			throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullTypeName((IEdmType)(object)payloadComplexType), ExtensionMethods.FullTypeName((IEdmType)(object)expectedComplexType)));
		}
	}

	internal static IEdmCollectionTypeReference ValidateCollectionType(IEdmTypeReference typeReference)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		IEdmCollectionTypeReference val = typeReference.AsCollectionOrNull();
		if (val != null && !typeReference.IsNonEntityCollectionType())
		{
			throw new ODataException(Strings.ValidationUtils_InvalidCollectionTypeReference(ExtensionMethods.TypeKind(typeReference)));
		}
		return val;
	}

	internal static void ValidateCollectionItem(object item, bool isNullable)
	{
		if (!isNullable && item == null)
		{
			throw new ODataException(Strings.ValidationUtils_NonNullableCollectionElementsMustNotBeNull);
		}
		if (item is ODataCollectionValue)
		{
			throw new ODataException(Strings.ValidationUtils_NestedCollectionsAreNotSupported);
		}
		if (item is ODataStreamReferenceValue)
		{
			throw new ODataException(Strings.ValidationUtils_StreamReferenceValuesNotSupportedInCollections);
		}
	}

	internal static void ValidateNullCollectionItem(IEdmTypeReference expectedItemType)
	{
		if (expectedItemType != null && expectedItemType.IsODataPrimitiveTypeKind() && !expectedItemType.IsNullable)
		{
			throw new ODataException(Strings.ValidationUtils_NullCollectionItemForNonNullableType(ExtensionMethods.FullName(expectedItemType)));
		}
	}

	internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmProperty edmProperty)
	{
		if (edmProperty != null && !EdmTypeSemantics.IsStream(edmProperty.Type))
		{
			throw new ODataException(Strings.ValidationUtils_MismatchPropertyKindForStreamProperty(streamProperty.Name));
		}
	}

	internal static void IncreaseAndValidateRecursionDepth(ref int recursionDepth, int maxDepth)
	{
		recursionDepth++;
		if (recursionDepth > maxDepth)
		{
			throw new ODataException(Strings.ValidationUtils_RecursionDepthLimitReached(maxDepth));
		}
	}

	internal static void ValidateOperationNotNull(ODataOperation operation, bool isAction)
	{
		if (operation == null)
		{
			string p = (isAction ? "ODataResource.Actions" : "ODataResource.Functions");
			throw new ODataException(Strings.ValidationUtils_EnumerableContainsANullItem(p));
		}
	}

	internal static void ValidateOperationMetadataNotNull(ODataOperation operation)
	{
		if (operation.Metadata == null)
		{
			throw new ODataException(Strings.ValidationUtils_ActionsAndFunctionsMustSpecifyMetadata(operation.GetType().Name));
		}
	}

	internal static void ValidateOperationTargetNotNull(ODataOperation operation)
	{
		if (operation.Target == null)
		{
			throw new ODataException(Strings.ValidationUtils_ActionsAndFunctionsMustSpecifyTarget(operation.GetType().Name));
		}
	}

	internal static void ValidateMediaResource(ODataResource resource, IEdmEntityType resourceType)
	{
		if (resourceType == null)
		{
			return;
		}
		if (resource.MediaResource == null)
		{
			if (resourceType.HasStream)
			{
				throw new ODataException(Strings.ValidationUtils_ResourceWithoutMediaResourceAndMLEType(ExtensionMethods.FullTypeName((IEdmType)(object)resourceType)));
			}
		}
		else if (!resourceType.HasStream)
		{
			throw new ODataException(Strings.ValidationUtils_ResourceWithMediaResourceAndNonMLEType(ExtensionMethods.FullTypeName((IEdmType)(object)resourceType)));
		}
	}

	internal static void ValidateIsExpectedPrimitiveType(object value, IEdmTypeReference expectedTypeReference)
	{
		Type type = value.GetType();
		IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(type);
		ValidateIsExpectedPrimitiveType(value, primitiveTypeReference, expectedTypeReference);
	}

	internal static void ValidateIsExpectedPrimitiveType(object value, IEdmPrimitiveTypeReference valuePrimitiveTypeReference, IEdmTypeReference expectedTypeReference)
	{
		if (valuePrimitiveTypeReference == null)
		{
			throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
		}
		if (!expectedTypeReference.IsODataPrimitiveTypeKind() && !expectedTypeReference.IsODataTypeDefinitionTypeKind())
		{
			throw new ODataException(Strings.ValidationUtils_NonPrimitiveTypeForPrimitiveValue(ExtensionMethods.FullName(expectedTypeReference)));
		}
		ValidateMetadataPrimitiveType(expectedTypeReference, (IEdmTypeReference)(object)valuePrimitiveTypeReference);
	}

	internal static void ValidateMetadataPrimitiveType(IEdmTypeReference expectedTypeReference, IEdmTypeReference typeReferenceFromValue)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEdmType definition = expectedTypeReference.Definition;
		IEdmPrimitiveType subtype = (IEdmPrimitiveType)typeReferenceFromValue.Definition;
		bool flag = expectedTypeReference.IsNullable == typeReferenceFromValue.IsNullable || (expectedTypeReference.IsNullable && !typeReferenceFromValue.IsNullable) || !typeReferenceFromValue.IsODataValueType();
		bool flag2 = definition.IsAssignableFrom((IEdmType)(object)subtype);
		if (!flag || !flag2)
		{
			throw new ODataException(Strings.ValidationUtils_IncompatiblePrimitiveItemType(ExtensionMethods.FullName(typeReferenceFromValue), typeReferenceFromValue.IsNullable, ExtensionMethods.FullName(expectedTypeReference), expectedTypeReference.IsNullable));
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0010", Justification = "Usage of ToString is safe in this context")]
	internal static void ValidateServiceDocumentElement(ODataServiceDocumentElement serviceDocumentElement, ODataFormat format)
	{
		if (serviceDocumentElement == null)
		{
			throw new ODataException(Strings.ValidationUtils_WorkspaceResourceMustNotContainNullItem);
		}
		if (serviceDocumentElement.Url == null)
		{
			throw new ODataException(Strings.ValidationUtils_ResourceMustSpecifyUrl);
		}
		if (format == ODataFormat.Json && string.IsNullOrEmpty(serviceDocumentElement.Name))
		{
			throw new ODataException(Strings.ValidationUtils_ResourceMustSpecifyName(serviceDocumentElement.Url.ToString()));
		}
	}

	internal static void ValidateServiceDocumentElementUrl(string serviceDocumentUrl)
	{
		if (serviceDocumentUrl == null)
		{
			throw new ODataException(Strings.ValidationUtils_ServiceDocumentElementUrlMustNotBeNull);
		}
	}

	internal static void ValidateTypeKind(EdmTypeKind actualTypeKind, EdmTypeKind expectedTypeKind, bool? expectStructuredType, string typeName)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if ((!expectStructuredType.HasValue || !expectStructuredType.Value || (!EdmTypeSemantics.IsStructured(expectedTypeKind) && (int)expectedTypeKind != 0) || !EdmTypeSemantics.IsStructured(actualTypeKind)) && expectedTypeKind != actualTypeKind)
		{
			if (typeName == null)
			{
				throw new ODataException(Strings.ValidationUtils_IncorrectTypeKindNoTypeName(((object)actualTypeKind).ToString(), ((object)expectedTypeKind).ToString()));
			}
			if (((int)actualTypeKind != 7 || (int)expectedTypeKind != 1) && ((int)actualTypeKind != 1 || (int)expectedTypeKind != 7))
			{
				throw new ODataException(Strings.ValidationUtils_IncorrectTypeKind(typeName, ((object)expectedTypeKind).ToString(), ((object)actualTypeKind).ToString()));
			}
		}
	}

	internal static void ValidateBoundaryString(string boundary)
	{
		if (boundary == null || boundary.Length == 0 || boundary.Length > 70)
		{
			throw new ODataException(Strings.ValidationUtils_InvalidBatchBoundaryDelimiterLength(boundary, 70));
		}
	}

	internal static bool IsValidPropertyName(string propertyName)
	{
		return propertyName.IndexOfAny(InvalidCharactersInPropertyNames) < 0;
	}

	internal static void ValidatePropertyName(string propertyName)
	{
		if (!IsValidPropertyName(propertyName))
		{
			string p = string.Join(", ", InvalidCharactersInPropertyNames.Select((char c) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { c })).ToArray());
			throw new ODataException(Strings.ValidationUtils_PropertiesMustNotContainReservedChars(propertyName, p));
		}
	}
}
