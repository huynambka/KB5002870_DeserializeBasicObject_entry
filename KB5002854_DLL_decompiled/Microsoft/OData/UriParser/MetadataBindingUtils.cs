using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class MetadataBindingUtils
{
	internal static SingleValueNode ConvertToTypeIfNeeded(SingleValueNode source, IEdmTypeReference targetTypeReference)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		if (targetTypeReference == null)
		{
			return source;
		}
		if (source.TypeReference != null)
		{
			if (EdmElementComparer.IsEquivalentTo(source.TypeReference, targetTypeReference))
			{
				if (EdmTypeSemantics.IsTypeDefinition(source.TypeReference))
				{
					return new ConvertNode(source, targetTypeReference);
				}
				return source;
			}
			if (EdmTypeSemantics.IsStructured(targetTypeReference) || targetTypeReference.IsStructuredCollectionType())
			{
				return new ConvertNode(source, targetTypeReference);
			}
			if (!TypePromotionUtils.CanConvertTo(source, source.TypeReference, targetTypeReference))
			{
				throw new ODataException(Strings.MetadataBinder_CannotConvertToType(ExtensionMethods.FullName(source.TypeReference), ExtensionMethods.FullName(targetTypeReference)));
			}
			ConstantNode constantNode = source as ConstantNode;
			if (EdmTypeSemantics.IsEnum(source.TypeReference) && constantNode != null)
			{
				return new ConstantNode(constantNode.Value, ODataUriUtils.ConvertToUriLiteral(constantNode.Value, ODataVersion.V4), targetTypeReference);
			}
			if (MetadataUtilsCommon.TryGetConstantNodePrimitiveLDMF(source, out var primitiveValue) && primitiveValue != null)
			{
				object primitiveValue2 = primitiveValue;
				IEdmType definition = ((IEdmTypeReference)EdmTypeSemantics.AsPrimitive(targetTypeReference)).Definition;
				object constantValue = ODataUriConversionUtils.CoerceNumericType(primitiveValue2, (IEdmPrimitiveType)(object)((definition is IEdmPrimitiveType) ? definition : null));
				if (string.IsNullOrEmpty(constantNode.LiteralText))
				{
					return new ConstantNode(constantValue);
				}
				ConstantNode constantNode2 = new ConstantNode(constantValue, constantNode.LiteralText);
				IEdmTypeReference typeReference = constantNode2.TypeReference;
				IEdmDecimalTypeReference val = (IEdmDecimalTypeReference)(object)((typeReference is IEdmDecimalTypeReference) ? typeReference : null);
				if (val != null)
				{
					IEdmDecimalTypeReference val2 = (IEdmDecimalTypeReference)targetTypeReference;
					int? precision = val.Precision;
					int? precision2 = val2.Precision;
					if (precision.GetValueOrDefault() != precision2.GetValueOrDefault() || precision.HasValue != precision2.HasValue || val.Scale != val2.Scale)
					{
						return new ConvertNode(constantNode2, targetTypeReference);
					}
					return constantNode2;
				}
				return constantNode2;
			}
			return new ConvertNode(source, targetTypeReference);
		}
		return new ConvertNode(source, targetTypeReference);
	}

	internal static IEdmType GetEdmType(this QueryNode segment)
	{
		if (segment is SingleValueNode { TypeReference: var typeReference })
		{
			if (typeReference == null)
			{
				return null;
			}
			return typeReference.Definition;
		}
		if (segment is CollectionNode { ItemType: var itemType })
		{
			if (itemType == null)
			{
				return null;
			}
			return itemType.Definition;
		}
		return null;
	}

	internal static IEdmTypeReference GetEdmTypeReference(this QueryNode segment)
	{
		if (segment is SingleValueNode singleValueNode)
		{
			return singleValueNode.TypeReference;
		}
		if (segment is CollectionNode collectionNode)
		{
			return collectionNode.ItemType;
		}
		return null;
	}
}
