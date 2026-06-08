using System;
using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

public static class EdmTypeSemantics
{
	public static bool IsCollection(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Collection;
	}

	public static bool IsEntity(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Entity;
	}

	public static bool IsEntityReference(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.EntityReference;
	}

	public static bool IsComplex(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Complex;
	}

	public static bool IsUntyped(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Untyped;
	}

	public static bool IsEnum(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Enum;
	}

	public static bool IsTypeDefinition(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.TypeDefinition;
	}

	public static bool IsStructured(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		switch (type.TypeKind())
		{
		case EdmTypeKind.Entity:
		case EdmTypeKind.Complex:
			return true;
		default:
			return false;
		}
	}

	public static bool IsStructured(this EdmTypeKind typeKind)
	{
		switch (typeKind)
		{
		case EdmTypeKind.Entity:
		case EdmTypeKind.Complex:
			return true;
		default:
			return false;
		}
	}

	public static bool IsPrimitive(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.TypeKind() == EdmTypeKind.Primitive;
	}

	public static bool IsBinary(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Binary;
	}

	public static bool IsBoolean(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Boolean;
	}

	public static bool IsTemporal(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.IsTemporal();
	}

	public static bool IsTemporal(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind.IsTemporal();
	}

	public static bool IsTemporal(this EdmPrimitiveTypeKind typeKind)
	{
		if (typeKind == EdmPrimitiveTypeKind.DateTimeOffset || typeKind == EdmPrimitiveTypeKind.Duration || typeKind == EdmPrimitiveTypeKind.TimeOfDay)
		{
			return true;
		}
		return false;
	}

	public static bool IsDuration(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Duration;
	}

	public static bool IsDate(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Date;
	}

	public static bool IsDateTimeOffset(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.DateTimeOffset;
	}

	public static bool IsDecimal(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.IsDecimal();
	}

	public static bool IsDecimal(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind == EdmPrimitiveTypeKind.Decimal;
	}

	public static bool IsFloating(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		EdmPrimitiveTypeKind edmPrimitiveTypeKind = type.PrimitiveKind();
		if (edmPrimitiveTypeKind == EdmPrimitiveTypeKind.Double || edmPrimitiveTypeKind == EdmPrimitiveTypeKind.Single)
		{
			return true;
		}
		return false;
	}

	public static bool IsSingle(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Single;
	}

	public static bool IsTimeOfDay(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.TimeOfDay;
	}

	public static bool IsDouble(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Double;
	}

	public static bool IsGuid(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Guid;
	}

	public static bool IsSignedIntegral(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		switch (type.PrimitiveKind())
		{
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
			return true;
		default:
			return false;
		}
	}

	public static bool IsSByte(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.SByte;
	}

	public static bool IsInt16(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Int16;
	}

	public static bool IsInt32(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Int32;
	}

	public static bool IsInt64(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Int64;
	}

	public static bool IsIntegral(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		switch (type.PrimitiveKind())
		{
		case EdmPrimitiveTypeKind.Byte:
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
			return true;
		default:
			return false;
		}
	}

	public static bool IsIntegral(this EdmPrimitiveTypeKind primitiveTypeKind)
	{
		switch (primitiveTypeKind)
		{
		case EdmPrimitiveTypeKind.Byte:
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
			return true;
		default:
			return false;
		}
	}

	public static bool IsByte(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Byte;
	}

	public static bool IsString(this IEdmTypeReference type)
	{
		return type.Definition.IsString();
	}

	public static bool IsString(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind == EdmPrimitiveTypeKind.String;
	}

	public static bool IsStream(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.PrimitiveKind() == EdmPrimitiveTypeKind.Stream;
	}

	public static bool IsSpatial(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.IsSpatial();
	}

	public static bool IsSpatial(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind.IsSpatial();
	}

	public static bool IsSpatial(this EdmPrimitiveTypeKind typeKind)
	{
		switch (typeKind)
		{
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			return true;
		default:
			return false;
		}
	}

	public static bool IsGeography(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind.IsGeography();
	}

	public static bool IsGeography(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.IsGeography();
	}

	public static bool IsGeography(this EdmPrimitiveTypeKind typeKind)
	{
		switch (typeKind)
		{
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
			return true;
		default:
			return false;
		}
	}

	public static bool IsGeometry(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (!(type is IEdmPrimitiveType edmPrimitiveType))
		{
			return false;
		}
		return edmPrimitiveType.PrimitiveKind.IsGeometry();
	}

	public static bool IsGeometry(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		return type.Definition.IsGeometry();
	}

	public static bool IsGeometry(this EdmPrimitiveTypeKind typeKind)
	{
		switch (typeKind)
		{
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			return true;
		default:
			return false;
		}
	}

	public static IEdmPrimitiveTypeReference AsPrimitive(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmPrimitiveTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.Primitive)
		{
			if (definition is IEdmPrimitiveType edmPrimitiveType)
			{
				switch (edmPrimitiveType.PrimitiveKind)
				{
				case EdmPrimitiveTypeKind.Boolean:
				case EdmPrimitiveTypeKind.Byte:
				case EdmPrimitiveTypeKind.Double:
				case EdmPrimitiveTypeKind.Guid:
				case EdmPrimitiveTypeKind.Int16:
				case EdmPrimitiveTypeKind.Int32:
				case EdmPrimitiveTypeKind.Int64:
				case EdmPrimitiveTypeKind.SByte:
				case EdmPrimitiveTypeKind.Single:
				case EdmPrimitiveTypeKind.Stream:
				case EdmPrimitiveTypeKind.Date:
					return new EdmPrimitiveTypeReference(edmPrimitiveType, type.IsNullable);
				case EdmPrimitiveTypeKind.Binary:
					return type.AsBinary();
				case EdmPrimitiveTypeKind.Decimal:
					return type.AsDecimal();
				case EdmPrimitiveTypeKind.String:
					return type.AsString();
				case EdmPrimitiveTypeKind.DateTimeOffset:
				case EdmPrimitiveTypeKind.Duration:
				case EdmPrimitiveTypeKind.TimeOfDay:
					return type.AsTemporal();
				case EdmPrimitiveTypeKind.Geography:
				case EdmPrimitiveTypeKind.GeographyPoint:
				case EdmPrimitiveTypeKind.GeographyLineString:
				case EdmPrimitiveTypeKind.GeographyPolygon:
				case EdmPrimitiveTypeKind.GeographyCollection:
				case EdmPrimitiveTypeKind.GeographyMultiPolygon:
				case EdmPrimitiveTypeKind.GeographyMultiLineString:
				case EdmPrimitiveTypeKind.GeographyMultiPoint:
				case EdmPrimitiveTypeKind.Geometry:
				case EdmPrimitiveTypeKind.GeometryPoint:
				case EdmPrimitiveTypeKind.GeometryLineString:
				case EdmPrimitiveTypeKind.GeometryPolygon:
				case EdmPrimitiveTypeKind.GeometryCollection:
				case EdmPrimitiveTypeKind.GeometryMultiPolygon:
				case EdmPrimitiveTypeKind.GeometryMultiLineString:
				case EdmPrimitiveTypeKind.GeometryMultiPoint:
					return type.AsSpatial();
				}
			}
		}
		else if (definition.TypeKind == EdmTypeKind.TypeDefinition)
		{
			IEdmPrimitiveType edmPrimitiveType2 = definition.UnderlyingType();
			if (!(type is IEdmTypeDefinitionReference edmTypeDefinitionReference))
			{
				return new EdmPrimitiveTypeReference(edmPrimitiveType2, type.IsNullable);
			}
			switch (edmPrimitiveType2.PrimitiveKind)
			{
			case EdmPrimitiveTypeKind.Binary:
				return new EdmBinaryTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable, edmTypeDefinitionReference.IsUnbounded, edmTypeDefinitionReference.MaxLength);
			case EdmPrimitiveTypeKind.Decimal:
				return new EdmDecimalTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable, edmTypeDefinitionReference.Precision, edmTypeDefinitionReference.Scale);
			case EdmPrimitiveTypeKind.String:
				return new EdmStringTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable, edmTypeDefinitionReference.IsUnbounded, edmTypeDefinitionReference.MaxLength, edmTypeDefinitionReference.IsUnicode);
			case EdmPrimitiveTypeKind.DateTimeOffset:
			case EdmPrimitiveTypeKind.Duration:
			case EdmPrimitiveTypeKind.TimeOfDay:
				return new EdmTemporalTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable, edmTypeDefinitionReference.Precision);
			case EdmPrimitiveTypeKind.Geography:
			case EdmPrimitiveTypeKind.GeographyPoint:
			case EdmPrimitiveTypeKind.GeographyLineString:
			case EdmPrimitiveTypeKind.GeographyPolygon:
			case EdmPrimitiveTypeKind.GeographyCollection:
			case EdmPrimitiveTypeKind.GeographyMultiPolygon:
			case EdmPrimitiveTypeKind.GeographyMultiLineString:
			case EdmPrimitiveTypeKind.GeographyMultiPoint:
			case EdmPrimitiveTypeKind.Geometry:
			case EdmPrimitiveTypeKind.GeometryPoint:
			case EdmPrimitiveTypeKind.GeometryLineString:
			case EdmPrimitiveTypeKind.GeometryPolygon:
			case EdmPrimitiveTypeKind.GeometryCollection:
			case EdmPrimitiveTypeKind.GeometryMultiPolygon:
			case EdmPrimitiveTypeKind.GeometryMultiLineString:
			case EdmPrimitiveTypeKind.GeometryMultiPoint:
				return new EdmSpatialTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable, edmTypeDefinitionReference.SpatialReferenceIdentifier);
			default:
				return new EdmPrimitiveTypeReference(edmPrimitiveType2, edmTypeDefinitionReference.IsNullable);
			}
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Primitive"));
		}
		return new BadPrimitiveTypeReference(text, type.IsNullable, list);
	}

	public static IEdmCollectionTypeReference AsCollection(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmCollectionTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.Collection)
		{
			return new EdmCollectionTypeReference((IEdmCollectionType)definition);
		}
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), type.FullName(), "Collection"));
		}
		return new EdmCollectionTypeReference(new BadCollectionType(list));
	}

	public static IEdmStructuredTypeReference AsStructured(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmStructuredTypeReference result)
		{
			return result;
		}
		switch (type.TypeKind())
		{
		case EdmTypeKind.Entity:
			return type.AsEntity();
		case EdmTypeKind.Complex:
			return type.AsComplex();
		default:
		{
			string text = type.FullName();
			List<EdmError> list = new List<EdmError>(type.TypeErrors());
			if (list.Count == 0)
			{
				list.AddRange(ConversionError(type.Location(), text, "Structured"));
			}
			return new BadEntityTypeReference(text, type.IsNullable, list);
		}
		}
	}

	public static IEdmEnumTypeReference AsEnum(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmEnumTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.Enum)
		{
			return new EdmEnumTypeReference((IEdmEnumType)definition, type.IsNullable);
		}
		string text = type.FullName();
		return new EdmEnumTypeReference(new BadEnumType(text, ConversionError(type.Location(), text, "Enum")), type.IsNullable);
	}

	public static IEdmTypeDefinitionReference AsTypeDefinition(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmTypeDefinitionReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.TypeDefinition)
		{
			return new EdmTypeDefinitionReference((IEdmTypeDefinition)definition, type.IsNullable);
		}
		string text = type.FullName();
		return new EdmTypeDefinitionReference(new BadTypeDefinition(text, ConversionError(type.Location(), text, "TypeDefinition")), type.IsNullable);
	}

	public static IEdmEntityTypeReference AsEntity(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmEntityTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.Entity)
		{
			return new EdmEntityTypeReference((IEdmEntityType)definition, type.IsNullable);
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Entity"));
		}
		return new BadEntityTypeReference(text, type.IsNullable, list);
	}

	public static IEdmEntityReferenceTypeReference AsEntityReference(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmEntityReferenceTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.EntityReference)
		{
			return new EdmEntityReferenceTypeReference((IEdmEntityReferenceType)definition, type.IsNullable);
		}
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), type.FullName(), "EntityReference"));
		}
		return new EdmEntityReferenceTypeReference(new BadEntityReferenceType(list), type.IsNullable);
	}

	public static IEdmComplexTypeReference AsComplex(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmComplexTypeReference result)
		{
			return result;
		}
		IEdmType definition = type.Definition;
		if (definition.TypeKind == EdmTypeKind.Complex)
		{
			return new EdmComplexTypeReference((IEdmComplexType)definition, type.IsNullable);
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Complex"));
		}
		return new BadComplexTypeReference(text, type.IsNullable, list);
	}

	public static IEdmSpatialTypeReference AsSpatial(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmSpatialTypeReference result)
		{
			return result;
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Spatial"));
		}
		return new BadSpatialTypeReference(text, type.IsNullable, list);
	}

	public static IEdmTemporalTypeReference AsTemporal(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmTemporalTypeReference result)
		{
			return result;
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Temporal"));
		}
		return new BadTemporalTypeReference(text, type.IsNullable, list);
	}

	public static IEdmDecimalTypeReference AsDecimal(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmDecimalTypeReference result)
		{
			return result;
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Decimal"));
		}
		return new BadDecimalTypeReference(text, type.IsNullable, list);
	}

	public static IEdmStringTypeReference AsString(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmStringTypeReference result)
		{
			return result;
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "String"));
		}
		return new BadStringTypeReference(text, type.IsNullable, list);
	}

	public static IEdmBinaryTypeReference AsBinary(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		if (type is IEdmBinaryTypeReference result)
		{
			return result;
		}
		string text = type.FullName();
		List<EdmError> list = new List<EdmError>(type.Errors());
		if (list.Count == 0)
		{
			list.AddRange(ConversionError(type.Location(), text, "Binary"));
		}
		return new BadBinaryTypeReference(text, type.IsNullable, list);
	}

	public static EdmPrimitiveTypeKind PrimitiveKind(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		IEdmType definition = type.Definition;
		if (definition.TypeKind != EdmTypeKind.Primitive)
		{
			return EdmPrimitiveTypeKind.None;
		}
		return ((IEdmPrimitiveType)definition).PrimitiveKind;
	}

	public static bool InheritsFrom(this IEdmStructuredType type, IEdmStructuredType potentialBaseType)
	{
		do
		{
			type = type.BaseType;
			if (type != null && type.IsEquivalentTo(potentialBaseType))
			{
				return true;
			}
		}
		while (type != null);
		return false;
	}

	public static bool IsOrInheritsFrom(this IEdmType thisType, IEdmType otherType)
	{
		if (thisType == null || otherType == null)
		{
			return false;
		}
		if (thisType.IsEquivalentTo(otherType))
		{
			return true;
		}
		EdmTypeKind typeKind = thisType.TypeKind;
		if (typeKind != otherType.TypeKind || (typeKind != EdmTypeKind.Entity && typeKind != EdmTypeKind.Complex))
		{
			return false;
		}
		return ((IEdmStructuredType)thisType).InheritsFrom((IEdmStructuredType)otherType);
	}

	public static bool IsOnSameTypeHierarchyLineWith(this IEdmType thisType, IEdmType otherType)
	{
		if (!thisType.IsOrInheritsFrom(otherType))
		{
			return otherType.IsOrInheritsFrom(thisType);
		}
		return true;
	}

	public static IEdmType AsActualType(this IEdmType type)
	{
		IEdmPrimitiveType edmPrimitiveType = type.UnderlyingType();
		return edmPrimitiveType ?? type;
	}

	internal static IEdmPrimitiveTypeReference GetPrimitiveTypeReference(this IEdmPrimitiveType type, bool isNullable)
	{
		switch (type.PrimitiveKind)
		{
		case EdmPrimitiveTypeKind.Boolean:
		case EdmPrimitiveTypeKind.Byte:
		case EdmPrimitiveTypeKind.Double:
		case EdmPrimitiveTypeKind.Guid:
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
		case EdmPrimitiveTypeKind.Single:
		case EdmPrimitiveTypeKind.Stream:
		case EdmPrimitiveTypeKind.Date:
			return new EdmPrimitiveTypeReference(type, isNullable);
		case EdmPrimitiveTypeKind.Binary:
			return new EdmBinaryTypeReference(type, isNullable);
		case EdmPrimitiveTypeKind.String:
			return new EdmStringTypeReference(type, isNullable);
		case EdmPrimitiveTypeKind.Decimal:
			return new EdmDecimalTypeReference(type, isNullable);
		case EdmPrimitiveTypeKind.DateTimeOffset:
		case EdmPrimitiveTypeKind.Duration:
		case EdmPrimitiveTypeKind.TimeOfDay:
			return new EdmTemporalTypeReference(type, isNullable);
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			return new EdmSpatialTypeReference(type, isNullable);
		default:
			throw new InvalidOperationException(Strings.EdmPrimitive_UnexpectedKind);
		}
	}

	internal static IEdmTypeReference GetTypeReference(this IEdmType type, bool isNullable)
	{
		if (type is IEdmPrimitiveType type2)
		{
			return type2.GetPrimitiveTypeReference(isNullable);
		}
		if (type is IEdmComplexType complexType)
		{
			return new EdmComplexTypeReference(complexType, isNullable);
		}
		if (type is IEdmEntityType entityType)
		{
			return new EdmEntityTypeReference(entityType, isNullable);
		}
		if (type is IEdmEnumType enumType)
		{
			return new EdmEnumTypeReference(enumType, isNullable);
		}
		throw new InvalidOperationException(Strings.EdmType_UnexpectedEdmType);
	}

	internal static IEdmPrimitiveType UnderlyingType(this IEdmType type)
	{
		if (type == null || type.TypeKind != EdmTypeKind.TypeDefinition)
		{
			return null;
		}
		return ((IEdmTypeDefinition)type).UnderlyingType;
	}

	internal static IEdmPrimitiveType UnderlyingType(this IEdmTypeReference type)
	{
		return type?.Definition.UnderlyingType();
	}

	internal static IEdmTypeReference AsActualTypeReference(this IEdmTypeReference type)
	{
		if (type == null || type.TypeKind() != EdmTypeKind.TypeDefinition)
		{
			return type;
		}
		return type.AsPrimitive();
	}

	internal static bool CanSpecifyMaxLength(this IEdmPrimitiveType type)
	{
		switch (type.PrimitiveKind)
		{
		case EdmPrimitiveTypeKind.Binary:
		case EdmPrimitiveTypeKind.String:
		case EdmPrimitiveTypeKind.Stream:
			return true;
		default:
			return false;
		}
	}

	private static IEnumerable<EdmError> ConversionError(EdmLocation location, string typeName, string typeKindName)
	{
		return new EdmError[1]
		{
			new EdmError(location, EdmErrorCode.TypeSemanticsCouldNotConvertTypeReference, Strings.TypeSemantics_CouldNotConvertTypeReference(typeName ?? "UnnamedType", typeKindName))
		};
	}
}
