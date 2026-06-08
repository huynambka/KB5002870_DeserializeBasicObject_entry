using System;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.JsonLight;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal static class ReaderValidationUtils
{
	internal static void ValidateMessageReaderSettings(ODataMessageReaderSettings messageReaderSettings, bool readingResponse)
	{
		if (messageReaderSettings.BaseUri != null && !messageReaderSettings.BaseUri.IsAbsoluteUri)
		{
			throw new ODataException(Strings.ReaderValidationUtils_MessageReaderSettingsBaseUriMustBeNullOrAbsolute(UriUtils.UriToString(messageReaderSettings.BaseUri)));
		}
	}

	internal static void ValidateEntityReferenceLink(ODataEntityReferenceLink link)
	{
		if (link.Url == null)
		{
			throw new ODataException(Strings.ReaderValidationUtils_EntityReferenceLinkMissingUri);
		}
	}

	internal static void ValidateStreamReferenceProperty(ODataProperty streamProperty, IEdmStructuredType structuredType, IEdmProperty streamEdmProperty, bool throwOnUndeclaredLinkProperty)
	{
		ValidationUtils.ValidateStreamReferenceProperty(streamProperty, streamEdmProperty);
		if (structuredType != null && structuredType.IsOpen && streamEdmProperty == null && throwOnUndeclaredLinkProperty)
		{
			ValidationUtils.ValidateOpenPropertyValue(streamProperty.Name, streamProperty.Value);
		}
	}

	internal static void ValidateNullValue(IEdmTypeReference expectedTypeReference, bool enablePrimitiveTypeConversion, bool validateNullValue, string propertyName, bool? isDynamicProperty)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (expectedTypeReference != null && (enablePrimitiveTypeConversion || (int)ExtensionMethods.TypeKind(expectedTypeReference) != 1))
		{
			ValidateNullValueAllowed(expectedTypeReference, validateNullValue, propertyName, isDynamicProperty);
		}
	}

	internal static IEdmProperty ValidatePropertyDefined(string propertyName, IEdmStructuredType owningStructuredType, bool throwOnUndeclaredPropertyForNonOpenType)
	{
		if (owningStructuredType == null)
		{
			return null;
		}
		IEdmProperty val = owningStructuredType.FindProperty(propertyName);
		if (val == null && !owningStructuredType.IsOpen && throwOnUndeclaredPropertyForNonOpenType)
		{
			throw new ODataException(Strings.ValidationUtils_PropertyDoesNotExistOnType(propertyName, ExtensionMethods.FullTypeName((IEdmType)(object)owningStructuredType)));
		}
		return val;
	}

	internal static ODataException GetPrimitiveTypeConversionException(IEdmPrimitiveTypeReference targetTypeReference, Exception innerException, string stringValue)
	{
		return new ODataException(Strings.ReaderValidationUtils_CannotConvertPrimitiveValue(stringValue, ExtensionMethods.FullName((IEdmTypeReference)(object)targetTypeReference)), innerException);
	}

	internal static IEdmType ResolvePayloadTypeName(IEdmModel model, IEdmTypeReference expectedTypeReference, string payloadTypeName, EdmTypeKind expectedTypeKind, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, out EdmTypeKind payloadTypeKind)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		if (payloadTypeName == null)
		{
			payloadTypeKind = (EdmTypeKind)0;
			return null;
		}
		if (payloadTypeName.Length == 0)
		{
			payloadTypeKind = (EdmTypeKind)(int)expectedTypeKind;
			return null;
		}
		IEdmType result = MetadataUtils.ResolveTypeNameForRead(model, (expectedTypeReference == null) ? null : expectedTypeReference.Definition, payloadTypeName, clientCustomTypeResolver, out payloadTypeKind);
		if ((int)payloadTypeKind == 0)
		{
			payloadTypeKind = (EdmTypeKind)(int)expectedTypeKind;
		}
		return result;
	}

	internal static IEdmTypeReference ResolvePayloadTypeNameAndComputeTargetType(EdmTypeKind expectedTypeKind, bool? expectStructuredType, IEdmType defaultPrimitivePayloadType, IEdmTypeReference expectedTypeReference, string payloadTypeName, IEdmModel model, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool throwIfTypeConflictsWithMetadata, bool enablePrimitiveTypeConversion, Func<EdmTypeKind> typeKindFromPayloadFunc, out EdmTypeKind targetTypeKind, out ODataTypeAnnotation typeAnnotation)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		typeAnnotation = null;
		EdmTypeKind payloadTypeKind;
		IEdmType payloadType = ResolvePayloadTypeName(model, expectedTypeReference, payloadTypeName, (EdmTypeKind)3, clientCustomTypeResolver, out payloadTypeKind);
		bool flag = expectStructuredType == true || (!expectStructuredType.HasValue && EdmTypeSemantics.IsStructured(payloadTypeKind));
		targetTypeKind = (EdmTypeKind)(int)ComputeTargetTypeKind(expectedTypeReference, flag, payloadTypeName, payloadTypeKind, clientCustomTypeResolver, throwIfTypeConflictsWithMetadata, enablePrimitiveTypeConversion, typeKindFromPayloadFunc);
		IEdmTypeReference val;
		if ((int)targetTypeKind == 1)
		{
			val = ResolveAndValidatePrimitiveTargetType(expectedTypeReference, payloadTypeKind, payloadType, payloadTypeName, defaultPrimitivePayloadType, model, clientCustomTypeResolver, enablePrimitiveTypeConversion, throwIfTypeConflictsWithMetadata);
		}
		else
		{
			val = ResolveAndValidateNonPrimitiveTargetType(targetTypeKind, expectedTypeReference, payloadTypeKind, payloadType, payloadTypeName, model, clientCustomTypeResolver, throwIfTypeConflictsWithMetadata);
			if (val != null)
			{
				typeAnnotation = CreateODataTypeAnnotation(payloadTypeName, payloadType, val);
			}
		}
		if (((int)expectedTypeKind != 0 || expectStructuredType == true) && val != null)
		{
			ValidationUtils.ValidateTypeKind(targetTypeKind, expectedTypeKind, flag, payloadTypeName);
		}
		return val;
	}

	internal static IEdmTypeReference ResolveAndValidatePrimitiveTargetType(IEdmTypeReference expectedTypeReference, EdmTypeKind payloadTypeKind, IEdmType payloadType, string payloadTypeName, IEdmType defaultPayloadType, IEdmModel model, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool enablePrimitiveTypeConversion, bool throwIfTypeConflictsWithMetadata)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_007d: Expected O, but got Unknown
		bool flag = clientCustomTypeResolver != null && payloadType != null;
		if ((int)payloadTypeKind != 0 && (!enablePrimitiveTypeConversion || throwIfTypeConflictsWithMetadata))
		{
			ValidationUtils.ValidateTypeKind(payloadTypeKind, (EdmTypeKind)1, null, payloadTypeName);
		}
		if (!model.IsUserModel())
		{
			return MetadataUtils.GetNullablePayloadTypeReference(payloadType ?? defaultPayloadType);
		}
		if (expectedTypeReference == null || flag || !enablePrimitiveTypeConversion)
		{
			return MetadataUtils.GetNullablePayloadTypeReference(payloadType ?? defaultPayloadType);
		}
		if (!throwIfTypeConflictsWithMetadata)
		{
			return expectedTypeReference;
		}
		if (payloadType != null && !MetadataUtilsCommon.CanConvertPrimitiveTypeTo(null, (IEdmPrimitiveType)EdmTypeSemantics.AsActualType(payloadType), (IEdmPrimitiveType)expectedTypeReference.Definition))
		{
			throw new ODataException(Strings.ValidationUtils_IncompatibleType(payloadTypeName, ExtensionMethods.FullName(expectedTypeReference)));
		}
		return expectedTypeReference;
	}

	internal static IEdmTypeReference ResolveAndValidateNonPrimitiveTargetType(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, EdmTypeKind payloadTypeKind, IEdmType payloadType, string payloadTypeName, IEdmModel model, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool throwIfTypeConflictsWithMetadata)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		bool flag = clientCustomTypeResolver != null && payloadType != null;
		if (!flag && model.IsUserModel() && (expectedTypeReference == null || throwIfTypeConflictsWithMetadata))
		{
			VerifyPayloadTypeDefined(payloadTypeName, payloadType);
		}
		if ((int)payloadTypeKind != 0 && (throwIfTypeConflictsWithMetadata || expectedTypeReference == null))
		{
			ValidationUtils.ValidateTypeKind(payloadTypeKind, expectedTypeKind, null, payloadTypeName);
		}
		if (!model.IsUserModel())
		{
			return null;
		}
		if (expectedTypeReference == null || flag)
		{
			return ResolveAndValidateTargetTypeWithNoExpectedType(expectedTypeKind, payloadType);
		}
		if (!throwIfTypeConflictsWithMetadata)
		{
			return ResolveAndValidateTargetTypeStrictValidationDisabled(expectedTypeKind, expectedTypeReference, payloadType);
		}
		return ResolveAndValidateTargetTypeStrictValidationEnabled(expectedTypeKind, expectedTypeReference, payloadType);
	}

	internal static void ValidateEncodingSupportedInBatch(Encoding encoding)
	{
		if (string.CompareOrdinal(Encoding.UTF8.WebName, encoding.WebName) != 0)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_MultiByteEncodingsNotSupported(encoding.WebName));
		}
	}

	internal static void ValidateEncodingSupportedInAsync(Encoding encoding)
	{
		if (string.CompareOrdinal(Encoding.UTF8.WebName, encoding.WebName) != 0)
		{
			throw new ODataException(Strings.ODataAsyncReader_MultiByteEncodingsNotSupported(encoding.WebName));
		}
	}

	internal static void ValidateResourceSetOrResourceContextUri(ODataJsonLightContextUriParseResult contextUriParseResult, ODataReaderCore.Scope scope, bool updateScope)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		if (contextUriParseResult.EdmType is IEdmCollectionType)
		{
			ValidateResourceSetContextUri(contextUriParseResult, scope, updateScope);
			return;
		}
		if (scope.NavigationSource == null)
		{
			if (updateScope)
			{
				scope.NavigationSource = contextUriParseResult.NavigationSource;
			}
		}
		else if (contextUriParseResult.NavigationSource != null && string.CompareOrdinal(scope.NavigationSource.FullNavigationSourceName(), contextUriParseResult.NavigationSource.FullNavigationSourceName()) != 0)
		{
			throw new ODataException(Strings.ReaderValidationUtils_ContextUriValidationInvalidExpectedEntitySet(UriUtils.UriToString(contextUriParseResult.ContextUri), contextUriParseResult.NavigationSource.FullNavigationSourceName(), scope.NavigationSource.FullNavigationSourceName()));
		}
		IEdmStructuredType val = (IEdmStructuredType)contextUriParseResult.EdmType;
		if (val == null)
		{
			return;
		}
		if (scope.ResourceType == null)
		{
			if (updateScope)
			{
				scope.ResourceType = val;
			}
		}
		else if (scope.ResourceType.IsAssignableFrom(val))
		{
			if (updateScope)
			{
				scope.ResourceType = val;
			}
		}
		else if (!val.IsAssignableFrom(scope.ResourceType))
		{
			throw new ODataException(Strings.ReaderValidationUtils_ContextUriValidationInvalidExpectedEntityType(UriUtils.UriToString(contextUriParseResult.ContextUri), ExtensionMethods.FullTypeName(contextUriParseResult.EdmType), ExtensionMethods.FullTypeName((IEdmType)(object)scope.ResourceType)));
		}
	}

	internal static IEdmTypeReference ValidateCollectionContextUriAndGetPayloadItemTypeReference(ODataJsonLightContextUriParseResult contextUriParseResult, IEdmTypeReference expectedItemTypeReference)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (contextUriParseResult == null || contextUriParseResult.EdmType == null)
		{
			return expectedItemTypeReference;
		}
		if (contextUriParseResult.EdmType is IEdmCollectionType)
		{
			IEdmCollectionType val = (IEdmCollectionType)contextUriParseResult.EdmType;
			if (expectedItemTypeReference != null && !expectedItemTypeReference.IsAssignableFrom(val.ElementType))
			{
				throw new ODataException(Strings.ReaderValidationUtils_ContextUriDoesNotReferTypeAssignableToExpectedType(UriUtils.UriToString(contextUriParseResult.ContextUri), ExtensionMethods.FullName(val.ElementType), ExtensionMethods.FullName(expectedItemTypeReference)));
			}
			return val.ElementType;
		}
		if (expectedItemTypeReference != null && !expectedItemTypeReference.Definition.IsAssignableFrom(contextUriParseResult.EdmType))
		{
			throw new ODataException(Strings.ReaderValidationUtils_ContextUriDoesNotReferTypeAssignableToExpectedType(UriUtils.UriToString(contextUriParseResult.ContextUri), ExtensionMethods.FullTypeName(contextUriParseResult.EdmType), ExtensionMethods.FullTypeName(expectedItemTypeReference.Definition)));
		}
		return contextUriParseResult.EdmType.ToTypeReference(nullable: true);
	}

	internal static void ValidateOperationProperty(object propertyValue, string propertyName, string metadata, string operationsHeader)
	{
		if (propertyValue == null)
		{
			throw new ODataException(Strings.ODataJsonOperationsDeserializerUtils_OperationPropertyCannotBeNull(propertyName, metadata, operationsHeader));
		}
	}

	private static IEdmTypeReference ResolveAndValidateTargetTypeWithNoExpectedType(EdmTypeKind expectedTypeKind, IEdmType payloadType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if (payloadType == null)
		{
			if ((int)expectedTypeKind == 2)
			{
				throw new ODataException(Strings.ReaderValidationUtils_ResourceWithoutType);
			}
			return null;
		}
		return payloadType.ToTypeReference(nullable: true);
	}

	private static IEdmTypeReference ResolveAndValidateTargetTypeStrictValidationDisabled(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, IEdmType payloadType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		switch (expectedTypeKind - 2)
		{
		case 1:
			if (payloadType != null && expectedTypeKind == payloadType.TypeKind && ((IEdmStructuredType)(object)ExtensionMethods.ComplexDefinition(EdmTypeSemantics.AsComplex(expectedTypeReference))).IsAssignableFrom((IEdmStructuredType)(IEdmComplexType)payloadType))
			{
				return payloadType.ToTypeReference(nullable: true);
			}
			break;
		case 0:
			if (payloadType != null && expectedTypeKind == payloadType.TypeKind && ((IEdmStructuredType)(object)ExtensionMethods.EntityDefinition(EdmTypeSemantics.AsEntity(expectedTypeReference))).IsAssignableFrom((IEdmStructuredType)(IEdmEntityType)payloadType))
			{
				return payloadType.ToTypeReference(nullable: true);
			}
			break;
		case 2:
			if (payloadType != null && expectedTypeKind == payloadType.TypeKind)
			{
				VerifyCollectionComplexItemType(expectedTypeReference, payloadType);
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ReaderValidationUtils_ResolveAndValidateTypeName_Strict_TypeKind));
		case 4:
		case 5:
			break;
		}
		return expectedTypeReference;
	}

	private static IEdmTypeReference ResolveAndValidateTargetTypeStrictValidationEnabled(EdmTypeKind expectedTypeKind, IEdmTypeReference expectedTypeReference, IEdmType payloadType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0060: Expected O, but got Unknown
		switch (expectedTypeKind - 2)
		{
		case 1:
			if (payloadType != null)
			{
				VerifyComplexType(expectedTypeReference, payloadType, failIfNotRelated: true);
				return payloadType.ToTypeReference(nullable: true);
			}
			break;
		case 0:
			if (payloadType != null)
			{
				IEdmTypeReference val = payloadType.ToTypeReference(nullable: true);
				ValidationUtils.ValidateEntityTypeIsAssignable((IEdmEntityTypeReference)expectedTypeReference, (IEdmEntityTypeReference)val);
				return val;
			}
			break;
		case 4:
			if (payloadType != null && string.CompareOrdinal(ExtensionMethods.FullTypeName(payloadType), ExtensionMethods.FullName(expectedTypeReference)) != 0)
			{
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullTypeName(payloadType), ExtensionMethods.FullName(expectedTypeReference)));
			}
			break;
		case 2:
			if (payloadType != null && !payloadType.IsElementTypeEquivalentTo(expectedTypeReference.Definition))
			{
				VerifyCollectionComplexItemType(expectedTypeReference, payloadType);
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullTypeName(payloadType), ExtensionMethods.FullName(expectedTypeReference)));
			}
			break;
		case 5:
			if (payloadType != null && !expectedTypeReference.Definition.IsAssignableFrom(payloadType))
			{
				throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullTypeName(payloadType), ExtensionMethods.FullName(expectedTypeReference)));
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ReaderValidationUtils_ResolveAndValidateTypeName_Strict_TypeKind));
		case 6:
			break;
		}
		return expectedTypeReference;
	}

	private static void VerifyPayloadTypeDefined(string payloadTypeName, IEdmType payloadType)
	{
		if (payloadTypeName != null && payloadType == null)
		{
			throw new ODataException(Strings.ValidationUtils_UnrecognizedTypeName(payloadTypeName));
		}
	}

	private static void VerifyComplexType(IEdmTypeReference expectedTypeReference, IEdmType payloadType, bool failIfNotRelated)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		IEdmStructuredType val = ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(expectedTypeReference));
		IEdmStructuredType val2 = (IEdmStructuredType)payloadType;
		if (!val.IsAssignableFrom(val2) && failIfNotRelated)
		{
			throw new ODataException(Strings.ValidationUtils_IncompatibleType(ExtensionMethods.FullTypeName((IEdmType)(object)val2), ExtensionMethods.FullTypeName((IEdmType)(object)val)));
		}
	}

	private static void VerifyCollectionComplexItemType(IEdmTypeReference expectedTypeReference, IEdmType payloadType)
	{
		IEdmCollectionTypeReference typeReference = ValidationUtils.ValidateCollectionType(expectedTypeReference);
		IEdmTypeReference collectionItemType = ((IEdmTypeReference)(object)typeReference).GetCollectionItemType();
		if (collectionItemType != null && collectionItemType.IsODataComplexTypeKind())
		{
			IEdmCollectionTypeReference typeReference2 = ValidationUtils.ValidateCollectionType(payloadType.ToTypeReference());
			IEdmTypeReference collectionItemType2 = ((IEdmTypeReference)(object)typeReference2).GetCollectionItemType();
			if (collectionItemType2 != null && collectionItemType2.IsODataComplexTypeKind())
			{
				VerifyComplexType(collectionItemType, collectionItemType2.Definition, failIfNotRelated: false);
			}
		}
	}

	private static ODataTypeAnnotation CreateODataTypeAnnotation(string payloadTypeName, IEdmType payloadType, IEdmTypeReference targetTypeReference)
	{
		if (payloadType != null && !EdmElementComparer.IsEquivalentTo(payloadType, targetTypeReference.Definition))
		{
			return new ODataTypeAnnotation(payloadTypeName, payloadType);
		}
		if (payloadType == null)
		{
			return new ODataTypeAnnotation();
		}
		return null;
	}

	private static EdmTypeKind ComputeTargetTypeKind(IEdmTypeReference expectedTypeReference, bool forResource, string payloadTypeName, EdmTypeKind payloadTypeKind, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool throwIfTypeConflictsWithMetadata, bool enablePrimitiveTypeConversion, Func<EdmTypeKind> typeKindFromPayloadFunc)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = clientCustomTypeResolver != null && (int)payloadTypeKind != 0;
		EdmTypeKind val = (EdmTypeKind)0;
		if (!flag)
		{
			val = ReaderUtils.GetExpectedTypeKind(expectedTypeReference, enablePrimitiveTypeConversion);
		}
		EdmTypeKind val2;
		if ((int)val != 0)
		{
			val2 = val;
		}
		else if ((int)payloadTypeKind != 0)
		{
			if (!forResource)
			{
				ValidationUtils.ValidateValueTypeKind(payloadTypeKind, payloadTypeName);
			}
			val2 = payloadTypeKind;
		}
		else
		{
			val2 = typeKindFromPayloadFunc();
		}
		if (ShouldValidatePayloadTypeKind(clientCustomTypeResolver, throwIfTypeConflictsWithMetadata, enablePrimitiveTypeConversion, expectedTypeReference, payloadTypeKind))
		{
			ValidationUtils.ValidateTypeKind(val2, ExtensionMethods.TypeKind(expectedTypeReference), null, payloadTypeName);
		}
		return val2;
	}

	private static bool ShouldValidatePayloadTypeKind(Func<IEdmType, string, IEdmType> clientCustomTypeResolver, bool throwIfTypeConflictsWithMetadata, bool enablePrimitiveTypeConversion, IEdmTypeReference expectedValueTypeReference, EdmTypeKind payloadTypeKind)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		bool flag = clientCustomTypeResolver != null && (int)payloadTypeKind != 0;
		if (expectedValueTypeReference != null)
		{
			if (!throwIfTypeConflictsWithMetadata && !flag)
			{
				if (expectedValueTypeReference.IsODataPrimitiveTypeKind())
				{
					return !enablePrimitiveTypeConversion;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static void ValidateNullValueAllowed(IEdmTypeReference expectedValueTypeReference, bool validateNullValue, string propertyName, bool? isDynamicProperty)
	{
		if (!validateNullValue || expectedValueTypeReference == null)
		{
			return;
		}
		if (expectedValueTypeReference.IsODataPrimitiveTypeKind())
		{
			if (!expectedValueTypeReference.IsNullable)
			{
				ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
			}
		}
		else if (expectedValueTypeReference.IsODataEnumTypeKind())
		{
			if (!expectedValueTypeReference.IsNullable)
			{
				ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
			}
		}
		else if (expectedValueTypeReference.IsNonEntityCollectionType())
		{
			if (isDynamicProperty != true)
			{
				ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
			}
		}
		else if (expectedValueTypeReference.IsODataComplexTypeKind())
		{
			IEdmComplexTypeReference val = EdmTypeSemantics.AsComplex(expectedValueTypeReference);
			if (!((IEdmTypeReference)val).IsNullable)
			{
				ThrowNullValueForNonNullableTypeException(expectedValueTypeReference, propertyName);
			}
		}
	}

	private static void ThrowNullValueForNonNullableTypeException(IEdmTypeReference expectedValueTypeReference, string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ODataException(Strings.ReaderValidationUtils_NullValueForNonNullableType(ExtensionMethods.FullName(expectedValueTypeReference)));
		}
		throw new ODataException(Strings.ReaderValidationUtils_NullNamedValueForNonNullableType(propertyName, ExtensionMethods.FullName(expectedValueTypeReference)));
	}

	private static void ValidateResourceSetContextUri(ODataJsonLightContextUriParseResult contextUriParseResult, ODataReaderCore.Scope scope, bool updateScope)
	{
	}
}
