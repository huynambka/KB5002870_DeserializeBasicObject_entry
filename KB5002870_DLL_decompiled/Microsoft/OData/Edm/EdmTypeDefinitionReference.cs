namespace Microsoft.OData.Edm;

public class EdmTypeDefinitionReference : EdmTypeReference, IEdmTypeDefinitionReference, IEdmTypeReference, IEdmElement
{
	public bool IsUnbounded { get; private set; }

	public int? MaxLength { get; private set; }

	public bool? IsUnicode { get; private set; }

	public int? Precision { get; private set; }

	public int? Scale { get; private set; }

	public int? SpatialReferenceIdentifier { get; private set; }

	public EdmTypeDefinitionReference(IEdmTypeDefinition typeDefinition, bool isNullable)
		: base(typeDefinition, isNullable)
	{
		IsUnbounded = false;
		MaxLength = null;
		IsUnicode = ComputeDefaultIsUnicode(typeDefinition);
		Precision = ComputeDefaultPrecision(typeDefinition);
		Scale = ComputeDefaultScale(typeDefinition);
		SpatialReferenceIdentifier = ComputeSrid(typeDefinition);
	}

	public EdmTypeDefinitionReference(IEdmTypeDefinition typeDefinition, bool isNullable, bool isUnbounded, int? maxLength, bool? isUnicode, int? precision, int? scale, int? spatialReferenceIdentifier)
		: base(typeDefinition, isNullable)
	{
		IsUnbounded = isUnbounded;
		MaxLength = maxLength;
		IsUnicode = isUnicode;
		Precision = precision;
		Scale = scale;
		SpatialReferenceIdentifier = spatialReferenceIdentifier;
	}

	private static bool? ComputeDefaultIsUnicode(IEdmTypeDefinition typeDefinition)
	{
		if (typeDefinition.UnderlyingType.IsString())
		{
			return true;
		}
		return null;
	}

	private static int? ComputeDefaultPrecision(IEdmTypeDefinition typeDefinition)
	{
		if (typeDefinition.UnderlyingType.IsTemporal())
		{
			return 0;
		}
		return null;
	}

	private static int? ComputeDefaultScale(IEdmTypeDefinition typeDefinition)
	{
		if (typeDefinition.UnderlyingType.IsDecimal())
		{
			return 0;
		}
		return null;
	}

	private static int? ComputeSrid(IEdmTypeDefinition typeDefinition)
	{
		if (typeDefinition.UnderlyingType.IsGeography())
		{
			return 4326;
		}
		if (typeDefinition.UnderlyingType.IsGeometry())
		{
			return 0;
		}
		return null;
	}
}
