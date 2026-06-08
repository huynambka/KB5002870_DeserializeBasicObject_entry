using System.Text;

namespace Microsoft.OData.Edm;

public static class ToTraceStringExtensionMethods
{
	public static string ToTraceString(this IEdmSchemaType schemaType)
	{
		return ((IEdmSchemaElement)schemaType).ToTraceString();
	}

	public static string ToTraceString(this IEdmSchemaElement schemaElement)
	{
		return schemaElement.FullName();
	}

	public static string ToTraceString(this IEdmType type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		switch (type.TypeKind)
		{
		case EdmTypeKind.Collection:
			return ((IEdmCollectionType)type).ToTraceString();
		case EdmTypeKind.EntityReference:
			return ((IEdmEntityReferenceType)type).ToTraceString();
		default:
			if (!(type is IEdmSchemaType schemaType))
			{
				return "UnknownType";
			}
			return schemaType.ToTraceString();
		}
	}

	public static string ToTraceString(this IEdmTypeReference type)
	{
		EdmUtil.CheckArgumentNull(type, "type");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('[');
		if (type.Definition != null)
		{
			stringBuilder.Append(type.Definition.ToTraceString());
			stringBuilder.AppendKeyValue("Nullable", type.IsNullable.ToString());
			if (type.IsPrimitive())
			{
				stringBuilder.AppendFacets(type.AsPrimitive());
			}
		}
		stringBuilder.Append(']');
		return stringBuilder.ToString();
	}

	public static string ToTraceString(this IEdmProperty property)
	{
		EdmUtil.CheckArgumentNull(property, "property");
		return ((property.Name != null) ? property.Name : "") + ":" + ((property.Type != null) ? property.Type.ToTraceString() : "");
	}

	private static string ToTraceString(this IEdmEntityReferenceType type)
	{
		return EdmTypeKind.EntityReference.ToString() + '(' + ((type.EntityType != null) ? type.EntityType.ToTraceString() : "") + ')';
	}

	private static string ToTraceString(this IEdmCollectionType type)
	{
		return EdmTypeKind.Collection.ToString() + '(' + ((type.ElementType != null) ? type.ElementType.ToTraceString() : "") + ')';
	}

	private static void AppendFacets(this StringBuilder sb, IEdmPrimitiveTypeReference type)
	{
		switch (type.PrimitiveKind())
		{
		case EdmPrimitiveTypeKind.Binary:
			sb.AppendBinaryFacets(type.AsBinary());
			break;
		case EdmPrimitiveTypeKind.Decimal:
			sb.AppendDecimalFacets(type.AsDecimal());
			break;
		case EdmPrimitiveTypeKind.String:
			sb.AppendStringFacets(type.AsString());
			break;
		case EdmPrimitiveTypeKind.DateTimeOffset:
		case EdmPrimitiveTypeKind.Duration:
			sb.AppendTemporalFacets(type.AsTemporal());
			break;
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
			sb.AppendSpatialFacets(type.AsSpatial());
			break;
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
			break;
		}
	}

	private static void AppendBinaryFacets(this StringBuilder sb, IEdmBinaryTypeReference type)
	{
		if (type.IsUnbounded || type.MaxLength.HasValue)
		{
			sb.AppendKeyValue("MaxLength", type.IsUnbounded ? "max" : type.MaxLength.ToString());
		}
	}

	private static void AppendStringFacets(this StringBuilder sb, IEdmStringTypeReference type)
	{
		if (type.IsUnbounded || type.MaxLength.HasValue)
		{
			sb.AppendKeyValue("MaxLength", type.IsUnbounded ? "max" : type.MaxLength.ToString());
		}
		if (type.IsUnicode.HasValue)
		{
			sb.AppendKeyValue("Unicode", type.IsUnicode.ToString());
		}
	}

	private static void AppendTemporalFacets(this StringBuilder sb, IEdmTemporalTypeReference type)
	{
		if (type.Precision.HasValue)
		{
			sb.AppendKeyValue("Precision", type.Precision.ToString());
		}
	}

	private static void AppendDecimalFacets(this StringBuilder sb, IEdmDecimalTypeReference type)
	{
		if (type.Precision.HasValue)
		{
			sb.AppendKeyValue("Precision", type.Precision.ToString());
		}
		if (type.Scale.HasValue)
		{
			sb.AppendKeyValue("Scale", type.Scale.ToString());
		}
	}

	private static void AppendSpatialFacets(this StringBuilder sb, IEdmSpatialTypeReference type)
	{
		sb.AppendKeyValue("SRID", type.SpatialReferenceIdentifier.HasValue ? type.SpatialReferenceIdentifier.ToString() : "Variable");
	}

	private static void AppendKeyValue(this StringBuilder sb, string key, string value)
	{
		sb.Append(' ');
		sb.Append(key);
		sb.Append('=');
		sb.Append(value);
	}
}
