namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlTemporalTypeReference : CsdlPrimitiveTypeReference
{
	public CsdlTemporalTypeReference(EdmPrimitiveTypeKind kind, int? precision, string typeName, bool isNullable, CsdlLocation location)
		: base(kind, typeName, isNullable, location)
	{
		base.Precision = precision;
	}
}
