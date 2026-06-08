using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Microsoft.OData.Metadata;

internal static class MetadataUtilsCommon
{
	internal static bool IsODataPrimitiveTypeKind(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsODataPrimitiveTypeKind();
	}

	internal static bool IsODataPrimitiveTypeKind(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		EdmTypeKind typeKind = type.TypeKind;
		if ((int)typeKind != 1)
		{
			return false;
		}
		return !type.IsStream();
	}

	internal static bool IsODataComplexTypeKind(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsODataComplexTypeKind();
	}

	internal static bool IsODataComplexTypeKind(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		return (int)type.TypeKind == 3;
	}

	internal static bool IsODataEnumTypeKind(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsODataEnumTypeKind();
	}

	internal static bool IsODataEnumTypeKind(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		EdmTypeKind typeKind = type.TypeKind;
		return (int)typeKind == 6;
	}

	internal static bool IsODataTypeDefinitionTypeKind(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsODataTypeDefinitionTypeKind();
	}

	internal static bool IsODataTypeDefinitionTypeKind(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		return (int)type.TypeKind == 7;
	}

	internal static bool IsODataEntityTypeKind(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsODataEntityTypeKind();
	}

	internal static bool IsODataEntityTypeKind(this IEdmType type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
		return (int)type.TypeKind == 2;
	}

	internal static bool IsODataValueType(this IEdmTypeReference typeReference)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		IEdmPrimitiveTypeReference val = typeReference.AsPrimitiveOrNull();
		if (val == null)
		{
			return false;
		}
		EdmPrimitiveTypeKind val2 = ExtensionMethods.PrimitiveKind(val);
		switch (val2 - 2)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 13:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsNonEntityCollectionType(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsNonEntityCollectionType();
	}

	internal static bool IsEntityCollectionType(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsEntityCollectionType();
	}

	internal static bool IsStructuredCollectionType(this IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(typeReference.Definition, "typeReference.Definition");
		return typeReference.Definition.IsStructuredCollectionType();
	}

	internal static bool IsNonEntityCollectionType(this IEdmType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		IEdmCollectionType val = (IEdmCollectionType)(object)((type is IEdmCollectionType) ? type : null);
		if (val == null || (val.ElementType != null && (int)ExtensionMethods.TypeKind(val.ElementType) == 2))
		{
			return false;
		}
		return true;
	}

	internal static bool IsEntityCollectionType(this IEdmType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		IEdmCollectionType val = (IEdmCollectionType)(object)((type is IEdmCollectionType) ? type : null);
		if (val == null || (val.ElementType != null && (int)ExtensionMethods.TypeKind(val.ElementType) != 2))
		{
			return false;
		}
		return true;
	}

	internal static bool IsStructuredCollectionType(this IEdmType type)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		IEdmCollectionType val = (IEdmCollectionType)(object)((type is IEdmCollectionType) ? type : null);
		if (val == null || (val.ElementType != null && (int)ExtensionMethods.TypeKind(val.ElementType) != 2 && (int)ExtensionMethods.TypeKind(val.ElementType) != 3))
		{
			return false;
		}
		return true;
	}

	internal static bool IsEntityOrEntityCollectionType(this IEdmType edmType)
	{
		IEdmEntityType entityType;
		return edmType.IsEntityOrEntityCollectionType(out entityType);
	}

	internal static bool IsEntityOrEntityCollectionType(this IEdmType edmType, out IEdmEntityType entityType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if ((int)edmType.TypeKind == 2)
		{
			entityType = (IEdmEntityType)edmType;
			return true;
		}
		if ((int)edmType.TypeKind != 4)
		{
			entityType = null;
			return false;
		}
		IEdmType definition = ((IEdmCollectionType)edmType).ElementType.Definition;
		entityType = (IEdmEntityType)(object)((definition is IEdmEntityType) ? definition : null);
		return entityType != null;
	}

	internal static bool IsStructuredOrStructuredCollectionType(this IEdmType edmType)
	{
		IEdmStructuredType structuredType;
		return edmType.IsStructuredOrStructuredCollectionType(out structuredType);
	}

	internal static bool IsStructuredOrStructuredCollectionType(this IEdmType edmType, out IEdmStructuredType structuredType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (EdmTypeSemantics.IsStructured(edmType.TypeKind))
		{
			structuredType = (IEdmStructuredType)edmType;
			return true;
		}
		if ((int)edmType.TypeKind != 4)
		{
			structuredType = null;
			return false;
		}
		IEdmType definition = ((IEdmCollectionType)edmType).ElementType.Definition;
		structuredType = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
		return structuredType != null;
	}

	internal static IEdmPrimitiveTypeReference AsPrimitiveOrNull(this IEdmTypeReference typeReference)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (typeReference == null)
		{
			return null;
		}
		if ((int)ExtensionMethods.TypeKind(typeReference) != 1 && (int)ExtensionMethods.TypeKind(typeReference) != 7)
		{
			return null;
		}
		return EdmTypeSemantics.AsPrimitive(typeReference);
	}

	internal static IEdmEntityTypeReference AsEntityOrNull(this IEdmTypeReference typeReference)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (typeReference == null)
		{
			return null;
		}
		if ((int)ExtensionMethods.TypeKind(typeReference) != 2)
		{
			return null;
		}
		return EdmTypeSemantics.AsEntity(typeReference);
	}

	internal static IEdmStructuredTypeReference AsStructuredOrNull(this IEdmTypeReference typeReference)
	{
		if (typeReference == null)
		{
			return null;
		}
		if (!EdmTypeSemantics.IsStructured(typeReference))
		{
			return null;
		}
		return EdmTypeSemantics.AsStructured(typeReference);
	}

	internal static bool CanConvertPrimitiveTypeTo(SingleValueNode sourceNodeOrNull, IEdmPrimitiveType sourcePrimitiveType, IEdmPrimitiveType targetPrimitiveType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected I4, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected I4, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected I4, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected I4, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected I4, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected I4, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Invalid comparison between Unknown and I4
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Invalid comparison between Unknown and I4
		EdmPrimitiveTypeKind primitiveKind = sourcePrimitiveType.PrimitiveKind;
		EdmPrimitiveTypeKind primitiveKind2 = targetPrimitiveType.PrimitiveKind;
		EdmPrimitiveTypeKind val = primitiveKind;
		switch (val - 3)
		{
		default:
		{
			if ((int)val != 32)
			{
				goto case 1;
			}
			EdmPrimitiveTypeKind val9 = primitiveKind2;
			if ((int)val9 == 4 || (int)val9 == 32)
			{
				return true;
			}
			break;
		}
		case 8:
		{
			EdmPrimitiveTypeKind val8 = primitiveKind2;
			switch (val8 - 5)
			{
			case 0:
			case 1:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
				return true;
			}
			break;
		}
		case 0:
		{
			EdmPrimitiveTypeKind val7 = primitiveKind2;
			switch (val7 - 3)
			{
			case 0:
			case 2:
			case 3:
			case 5:
			case 6:
			case 7:
			case 9:
				return true;
			}
			break;
		}
		case 5:
		{
			EdmPrimitiveTypeKind val6 = primitiveKind2;
			switch (val6 - 5)
			{
			case 0:
			case 1:
			case 3:
			case 4:
			case 5:
			case 7:
				return true;
			}
			break;
		}
		case 6:
		{
			EdmPrimitiveTypeKind val5 = primitiveKind2;
			switch (val5 - 5)
			{
			case 0:
			case 1:
			case 4:
			case 5:
			case 7:
				return true;
			}
			break;
		}
		case 7:
		{
			EdmPrimitiveTypeKind val4 = primitiveKind2;
			switch (val4 - 5)
			{
			default:
				switch (val4 - 10)
				{
				case 0:
				case 2:
					break;
				default:
					goto end_IL_012b;
				}
				goto case 0;
			case 0:
			case 1:
				{
					return true;
				}
				end_IL_012b:
				break;
			}
			break;
		}
		case 9:
		{
			EdmPrimitiveTypeKind val3 = primitiveKind2;
			switch (val3 - 5)
			{
			default:
				if ((int)val3 != 12)
				{
					break;
				}
				goto case 1;
			case 1:
				return true;
			case 0:
			{
				object primitiveValue2;
				return TryGetConstantNodePrimitiveLDMF(sourceNodeOrNull, out primitiveValue2);
			}
			}
			break;
		}
		case 3:
		{
			EdmPrimitiveTypeKind val2 = primitiveKind2;
			switch (val2 - 5)
			{
			case 1:
				return true;
			case 0:
			{
				object primitiveValue;
				return TryGetConstantNodePrimitiveLDMF(sourceNodeOrNull, out primitiveValue);
			}
			}
			break;
		}
		case 1:
		case 2:
		case 4:
			if (primitiveKind != primitiveKind2)
			{
				return targetPrimitiveType.IsAssignableFrom(sourcePrimitiveType);
			}
			return true;
		}
		return false;
	}

	internal static bool TryGetConstantNodePrimitiveLDMF(SingleValueNode sourceNodeOrNull, out object primitiveValue)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected I4, but got Unknown
		primitiveValue = null;
		if (sourceNodeOrNull is ConstantNode constantNode)
		{
			IEdmType definition = ((IEdmTypeReference)constantNode.TypeReference.AsPrimitiveOrNull()).Definition;
			IEdmPrimitiveType val = (IEdmPrimitiveType)(object)((definition is IEdmPrimitiveType) ? definition : null);
			if (val != null)
			{
				EdmPrimitiveTypeKind primitiveKind = val.PrimitiveKind;
				switch (primitiveKind - 5)
				{
				case 0:
				case 1:
				case 4:
				case 5:
				case 7:
					primitiveValue = constantNode.Value;
					return true;
				default:
					return false;
				}
			}
		}
		return false;
	}
}
