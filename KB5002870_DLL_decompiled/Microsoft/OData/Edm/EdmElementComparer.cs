using System;

namespace Microsoft.OData.Edm;

public static class EdmElementComparer
{
	public static bool IsEquivalentTo(this IEdmType thisType, IEdmType otherType)
	{
		if (thisType == otherType)
		{
			return true;
		}
		if (thisType == null || otherType == null)
		{
			return false;
		}
		thisType = thisType.AsActualType();
		otherType = otherType.AsActualType();
		if (thisType.TypeKind != otherType.TypeKind)
		{
			return false;
		}
		switch (thisType.TypeKind)
		{
		case EdmTypeKind.Primitive:
			return ((IEdmPrimitiveType)thisType).IsEquivalentTo((IEdmPrimitiveType)otherType);
		case EdmTypeKind.Entity:
		case EdmTypeKind.Complex:
		case EdmTypeKind.Enum:
			return ((IEdmSchemaType)thisType).IsEquivalentTo((IEdmSchemaType)otherType);
		case EdmTypeKind.Collection:
			return ((IEdmCollectionType)thisType).IsEquivalentTo((IEdmCollectionType)otherType);
		case EdmTypeKind.EntityReference:
			return ((IEdmEntityReferenceType)thisType).IsEquivalentTo((IEdmEntityReferenceType)otherType);
		case EdmTypeKind.None:
			return otherType.TypeKind == EdmTypeKind.None;
		default:
			throw new InvalidOperationException(Strings.UnknownEnumVal_TypeKind(thisType.TypeKind));
		}
	}

	public static bool IsEquivalentTo(this IEdmTypeReference thisType, IEdmTypeReference otherType)
	{
		if (thisType == otherType)
		{
			return true;
		}
		if (thisType == null || otherType == null)
		{
			return false;
		}
		thisType = thisType.AsActualTypeReference();
		otherType = otherType.AsActualTypeReference();
		EdmTypeKind edmTypeKind = thisType.TypeKind();
		if (edmTypeKind != otherType.TypeKind())
		{
			return false;
		}
		if (edmTypeKind == EdmTypeKind.Primitive)
		{
			return ((IEdmPrimitiveTypeReference)thisType).IsEquivalentTo((IEdmPrimitiveTypeReference)otherType);
		}
		if (thisType.IsNullable == otherType.IsNullable)
		{
			return thisType.Definition.IsEquivalentTo(otherType.Definition);
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmPrimitiveType thisType, IEdmPrimitiveType otherType)
	{
		if (thisType.PrimitiveKind == otherType.PrimitiveKind)
		{
			return thisType.FullName() == otherType.FullName();
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmSchemaType thisType, IEdmSchemaType otherType)
	{
		return object.ReferenceEquals(thisType, otherType);
	}

	private static bool IsEquivalentTo(this IEdmCollectionType thisType, IEdmCollectionType otherType)
	{
		return thisType.ElementType.IsEquivalentTo(otherType.ElementType);
	}

	private static bool IsEquivalentTo(this IEdmEntityReferenceType thisType, IEdmEntityReferenceType otherType)
	{
		return thisType.EntityType.IsEquivalentTo(otherType.EntityType);
	}

	private static bool IsEquivalentTo(this IEdmPrimitiveTypeReference thisType, IEdmPrimitiveTypeReference otherType)
	{
		EdmPrimitiveTypeKind edmPrimitiveTypeKind = thisType.PrimitiveKind();
		if (edmPrimitiveTypeKind != otherType.PrimitiveKind())
		{
			return false;
		}
		switch (edmPrimitiveTypeKind)
		{
		case EdmPrimitiveTypeKind.Binary:
			return (thisType as IEdmBinaryTypeReference).IsEquivalentTo(otherType as IEdmBinaryTypeReference);
		case EdmPrimitiveTypeKind.Decimal:
			return (thisType as IEdmDecimalTypeReference).IsEquivalentTo(otherType as IEdmDecimalTypeReference);
		case EdmPrimitiveTypeKind.String:
			return (thisType as IEdmStringTypeReference).IsEquivalentTo(otherType as IEdmStringTypeReference);
		case EdmPrimitiveTypeKind.DateTimeOffset:
		case EdmPrimitiveTypeKind.Duration:
			return (thisType as IEdmTemporalTypeReference).IsEquivalentTo(otherType as IEdmTemporalTypeReference);
		default:
			if (edmPrimitiveTypeKind.IsSpatial())
			{
				return (thisType as IEdmSpatialTypeReference).IsEquivalentTo(otherType as IEdmSpatialTypeReference);
			}
			if (thisType.IsNullable == otherType.IsNullable)
			{
				return thisType.Definition.IsEquivalentTo(otherType.Definition);
			}
			return false;
		}
	}

	private static bool IsEquivalentTo(this IEdmBinaryTypeReference thisType, IEdmBinaryTypeReference otherType)
	{
		if (thisType != null && otherType != null && thisType.IsNullable == otherType.IsNullable && thisType.IsUnbounded == otherType.IsUnbounded)
		{
			return thisType.MaxLength == otherType.MaxLength;
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmDecimalTypeReference thisType, IEdmDecimalTypeReference otherType)
	{
		if (thisType != null && otherType != null && thisType.IsNullable == otherType.IsNullable && thisType.Precision == otherType.Precision)
		{
			return thisType.Scale == otherType.Scale;
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmTemporalTypeReference thisType, IEdmTemporalTypeReference otherType)
	{
		if (thisType != null && otherType != null && thisType.TypeKind() == otherType.TypeKind() && thisType.IsNullable == otherType.IsNullable)
		{
			return thisType.Precision == otherType.Precision;
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmStringTypeReference thisType, IEdmStringTypeReference otherType)
	{
		if (thisType != null && otherType != null && thisType.IsNullable == otherType.IsNullable && thisType.IsUnbounded == otherType.IsUnbounded && thisType.MaxLength == otherType.MaxLength)
		{
			return thisType.IsUnicode == otherType.IsUnicode;
		}
		return false;
	}

	private static bool IsEquivalentTo(this IEdmSpatialTypeReference thisType, IEdmSpatialTypeReference otherType)
	{
		if (thisType != null && otherType != null && thisType.IsNullable == otherType.IsNullable)
		{
			return thisType.SpatialReferenceIdentifier == otherType.SpatialReferenceIdentifier;
		}
		return false;
	}
}
