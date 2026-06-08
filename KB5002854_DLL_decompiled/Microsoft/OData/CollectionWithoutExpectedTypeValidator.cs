using System;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class CollectionWithoutExpectedTypeValidator
{
	private readonly bool itemTypeDerivedFromCollectionValue;

	private string itemTypeName;

	private IEdmPrimitiveType primitiveItemType;

	private EdmTypeKind itemTypeKind;

	internal string ItemTypeNameFromCollection
	{
		get
		{
			if (!itemTypeDerivedFromCollectionValue)
			{
				return null;
			}
			return itemTypeName;
		}
	}

	internal EdmTypeKind ItemTypeKindFromCollection
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (!itemTypeDerivedFromCollectionValue)
			{
				return (EdmTypeKind)0;
			}
			return itemTypeKind;
		}
	}

	internal CollectionWithoutExpectedTypeValidator(string itemTypeNameFromCollection)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (itemTypeNameFromCollection != null)
		{
			itemTypeName = GetItemTypeFullName(itemTypeNameFromCollection);
			itemTypeKind = ComputeExpectedTypeKind(itemTypeName, out primitiveItemType);
			itemTypeDerivedFromCollectionValue = true;
		}
	}

	internal void ValidateCollectionItem(string collectionItemTypeName, EdmTypeKind collectionItemTypeKind)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		if ((int)collectionItemTypeKind != 1 && (int)collectionItemTypeKind != 6 && (int)collectionItemTypeKind != 3)
		{
			throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_InvalidItemTypeKind(collectionItemTypeKind));
		}
		if (itemTypeDerivedFromCollectionValue)
		{
			collectionItemTypeName = collectionItemTypeName ?? itemTypeName;
			ValidateCollectionItemTypeNameAndKind(collectionItemTypeName, collectionItemTypeKind);
			return;
		}
		if ((int)itemTypeKind == 0)
		{
			itemTypeKind = ((collectionItemTypeName == null) ? collectionItemTypeKind : ComputeExpectedTypeKind(collectionItemTypeName, out primitiveItemType));
			if (collectionItemTypeName == null)
			{
				itemTypeKind = collectionItemTypeKind;
				if ((int)itemTypeKind == 1)
				{
					itemTypeName = "Edm.String";
					primitiveItemType = ExtensionMethods.PrimitiveDefinition((IEdmPrimitiveTypeReference)(object)EdmCoreModel.Instance.GetString(false));
				}
				else
				{
					itemTypeName = null;
					primitiveItemType = null;
				}
			}
			else
			{
				itemTypeKind = ComputeExpectedTypeKind(collectionItemTypeName, out primitiveItemType);
				itemTypeName = collectionItemTypeName;
			}
		}
		if (collectionItemTypeName == null && (int)collectionItemTypeKind == 1)
		{
			collectionItemTypeName = "Edm.String";
		}
		ValidateCollectionItemTypeNameAndKind(collectionItemTypeName, collectionItemTypeKind);
	}

	private static EdmTypeKind ComputeExpectedTypeKind(string typeName, out IEdmPrimitiveType primitiveItemType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		IEdmSchemaType val = EdmCoreModel.Instance.FindDeclaredType(typeName);
		if (val != null)
		{
			primitiveItemType = (IEdmPrimitiveType)val;
			return (EdmTypeKind)1;
		}
		primitiveItemType = null;
		return (EdmTypeKind)3;
	}

	private static string GetItemTypeFullName(string typeName)
	{
		IEdmSchemaType val = EdmCoreModel.Instance.FindDeclaredType(typeName);
		if (val != null)
		{
			return ExtensionMethods.FullName((IEdmSchemaElement)(object)val);
		}
		return typeName;
	}

	private void ValidateCollectionItemTypeNameAndKind(string collectionItemTypeName, EdmTypeKind collectionItemTypeKind)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (itemTypeKind != collectionItemTypeKind)
		{
			throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeKind(collectionItemTypeKind, itemTypeKind));
		}
		if ((int)itemTypeKind == 1)
		{
			if (!string.IsNullOrEmpty(itemTypeName) && itemTypeName.Equals(collectionItemTypeName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (EdmTypeSemantics.IsSpatial((IEdmType)(object)primitiveItemType))
			{
				EdmPrimitiveTypeKind primitiveTypeKind = EdmCoreModel.Instance.GetPrimitiveTypeKind(collectionItemTypeName);
				IEdmPrimitiveType primitiveType = EdmCoreModel.Instance.GetPrimitiveType(primitiveTypeKind);
				if (itemTypeDerivedFromCollectionValue)
				{
					if (primitiveItemType.IsAssignableFrom(primitiveType))
					{
						return;
					}
				}
				else
				{
					IEdmPrimitiveType commonBaseType = primitiveItemType.GetCommonBaseType(primitiveType);
					if (commonBaseType != null)
					{
						primitiveItemType = commonBaseType;
						itemTypeName = ExtensionMethods.FullTypeName((IEdmType)(object)commonBaseType);
						return;
					}
				}
			}
			throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName(collectionItemTypeName, itemTypeName));
		}
		if (string.CompareOrdinal(itemTypeName, collectionItemTypeName) != 0)
		{
			throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName(collectionItemTypeName, itemTypeName));
		}
	}
}
