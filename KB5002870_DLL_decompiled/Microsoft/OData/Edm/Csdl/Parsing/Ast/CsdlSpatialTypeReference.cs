namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlSpatialTypeReference : CsdlPrimitiveTypeReference
{
	private readonly int? srid;

	public int? Srid => srid;

	public CsdlSpatialTypeReference(EdmPrimitiveTypeKind kind, int? srid, string typeName, bool isNullable, CsdlLocation location)
		: base(kind, typeName, isNullable, location)
	{
		this.srid = srid;
	}
}
