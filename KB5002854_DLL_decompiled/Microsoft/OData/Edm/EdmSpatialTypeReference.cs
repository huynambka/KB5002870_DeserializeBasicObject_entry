namespace Microsoft.OData.Edm;

public class EdmSpatialTypeReference : EdmPrimitiveTypeReference, IEdmSpatialTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	private readonly int? spatialReferenceIdentifier;

	public int? SpatialReferenceIdentifier => spatialReferenceIdentifier;

	public EdmSpatialTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: this(definition, isNullable, null)
	{
		EdmUtil.CheckArgumentNull(definition, "definition");
		switch (definition.PrimitiveKind)
		{
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
			spatialReferenceIdentifier = 4326;
			break;
		default:
			spatialReferenceIdentifier = 0;
			break;
		}
	}

	public EdmSpatialTypeReference(IEdmPrimitiveType definition, bool isNullable, int? spatialReferenceIdentifier)
		: base(definition, isNullable)
	{
		this.spatialReferenceIdentifier = spatialReferenceIdentifier;
	}
}
