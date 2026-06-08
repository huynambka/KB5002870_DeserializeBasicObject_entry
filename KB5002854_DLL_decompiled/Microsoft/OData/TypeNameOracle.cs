using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal class TypeNameOracle
{
	internal static IEdmType ResolveAndValidateTypeName(IEdmModel model, string typeName, EdmTypeKind expectedTypeKind, bool? expectStructuredType, IWriterValidator writerValidator)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (typeName == null)
		{
			if (model.IsUserModel())
			{
				throw new ODataException(Strings.WriterValidationUtils_MissingTypeNameWithMetadata);
			}
			return null;
		}
		if (typeName.Length == 0)
		{
			throw new ODataException(Strings.ValidationUtils_TypeNameMustNotBeEmpty);
		}
		if (!model.IsUserModel())
		{
			return null;
		}
		IEdmType val = MetadataUtils.ResolveTypeNameForWrite(model, typeName);
		if (val == null)
		{
			throw new ODataException(Strings.ValidationUtils_UnrecognizedTypeName(typeName));
		}
		writerValidator.ValidateTypeKind(val.TypeKind, expectedTypeKind, expectStructuredType, val);
		return val;
	}

	internal static IEdmStructuredType ResolveAndValidateTypeFromTypeName(IEdmModel model, IEdmStructuredType expectedType, string typeName, IWriterValidator writerValidator)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		if (typeName == null && expectedType != null)
		{
			return expectedType;
		}
		IEdmStructuredType val = (IEdmStructuredType)ResolveAndValidateTypeName(model, typeName, (EdmTypeKind)0, true, writerValidator);
		IEdmTypeReference val2 = ResolveTypeFromMetadataAndValue(((IEdmType)(object)expectedType).ToTypeReference(), ((IEdmType)(object)val)?.ToTypeReference(), writerValidator);
		if (val2 != null)
		{
			return ExtensionMethods.ToStructuredType(val2);
		}
		return null;
	}

	internal static IEdmTypeReference ResolveAndValidateTypeForPrimitiveValue(ODataPrimitiveValue primitiveValue)
	{
		return (IEdmTypeReference)(object)EdmLibraryExtensions.GetPrimitiveTypeReference(primitiveValue.Value.GetType());
	}

	internal static IEdmTypeReference ResolveAndValidateTypeForEnumValue(IEdmModel model, ODataEnumValue enumValue, bool isOpenPropertyType)
	{
		ValidateIfTypeNameMissing(enumValue.TypeName, model, isOpenPropertyType);
		return null;
	}

	internal static IEdmTypeReference ResolveAndValidateTypeForCollectionValue(IEdmModel model, IEdmTypeReference typeReferenceFromMetadata, ODataCollectionValue collectionValue, bool isOpenPropertyType, IWriterValidator writerValidator)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		string typeName = collectionValue.TypeName;
		ValidateIfTypeNameMissing(typeName, model, isOpenPropertyType);
		IEdmType val = ((typeName == null) ? null : ResolveAndValidateTypeName(model, typeName, (EdmTypeKind)4, false, writerValidator));
		if (typeReferenceFromMetadata != null)
		{
			writerValidator.ValidateTypeKind((EdmTypeKind)4, ExtensionMethods.TypeKind(typeReferenceFromMetadata), false, val);
		}
		IEdmTypeReference val2 = ResolveTypeFromMetadataAndValue(typeReferenceFromMetadata, val?.ToTypeReference(), writerValidator);
		if (val2 != null)
		{
			if (typeReferenceFromMetadata != null)
			{
				val2 = typeReferenceFromMetadata;
			}
			val2 = (IEdmTypeReference)(object)ValidationUtils.ValidateCollectionType(val2);
		}
		return val2;
	}

	internal static bool TryGetTypeNameFromAnnotation(ODataValue value, out string propertyName)
	{
		if (value.TypeAnnotation != null)
		{
			propertyName = value.TypeAnnotation.TypeName;
			return true;
		}
		propertyName = null;
		return false;
	}

	protected static string GetTypeNameFromValue(object value)
	{
		if (value is ODataPrimitiveValue oDataPrimitiveValue)
		{
			IEdmPrimitiveTypeReference primitiveTypeReference = EdmLibraryExtensions.GetPrimitiveTypeReference(oDataPrimitiveValue.Value.GetType());
			if (primitiveTypeReference != null)
			{
				return ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveTypeReference);
			}
			return null;
		}
		if (value is ODataEnumValue oDataEnumValue)
		{
			return oDataEnumValue.TypeName;
		}
		if (value is ODataCollectionValue oDataCollectionValue)
		{
			return EdmLibraryExtensions.GetCollectionTypeFullName(oDataCollectionValue.TypeName);
		}
		IEdmPrimitiveTypeReference primitiveTypeReference2 = EdmLibraryExtensions.GetPrimitiveTypeReference(value.GetType());
		if (primitiveTypeReference2 == null)
		{
			throw new ODataException(Strings.ValidationUtils_UnsupportedPrimitiveType(value.GetType().FullName));
		}
		return ExtensionMethods.FullName((IEdmTypeReference)(object)primitiveTypeReference2);
	}

	private static void ValidateIfTypeNameMissing(string typeName, IEdmModel model, bool isOpenPropertyType)
	{
		if (typeName == null && model.IsUserModel() && isOpenPropertyType)
		{
			throw new ODataException(Strings.WriterValidationUtils_MissingTypeNameWithMetadata);
		}
	}

	private static IEdmTypeReference ResolveTypeFromMetadataAndValue(IEdmTypeReference typeReferenceFromMetadata, IEdmTypeReference typeReferenceFromValue, IWriterValidator writerValidator)
	{
		if (typeReferenceFromMetadata == null)
		{
			return typeReferenceFromValue;
		}
		if (typeReferenceFromValue == null)
		{
			return typeReferenceFromMetadata;
		}
		writerValidator.ValidateTypeReference(typeReferenceFromMetadata, typeReferenceFromValue);
		return typeReferenceFromValue;
	}
}
