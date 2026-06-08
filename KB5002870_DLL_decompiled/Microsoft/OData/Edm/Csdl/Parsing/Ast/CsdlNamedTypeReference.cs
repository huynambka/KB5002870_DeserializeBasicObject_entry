namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlNamedTypeReference : CsdlTypeReference
{
	public bool IsUnbounded { get; protected set; }

	public int? MaxLength { get; protected set; }

	public bool? IsUnicode { get; protected set; }

	public int? Precision { get; protected set; }

	public int? Scale { get; protected set; }

	public int? SpatialReferenceIdentifier { get; protected set; }

	public string FullName { get; protected set; }

	public CsdlNamedTypeReference(string fullName, bool isNullable, CsdlLocation location)
		: this(isUnbounded: false, null, null, null, null, null, fullName, isNullable, location)
	{
	}

	public CsdlNamedTypeReference(bool isUnbounded, int? maxLength, bool? isUnicode, int? precision, int? scale, int? spatialReferenceIdentifier, string fullName, bool isNullable, CsdlLocation location)
		: base(isNullable, location)
	{
		IsUnbounded = isUnbounded;
		MaxLength = maxLength;
		IsUnicode = isUnicode;
		Precision = precision;
		Scale = scale;
		SpatialReferenceIdentifier = spatialReferenceIdentifier;
		FullName = fullName;
	}
}
