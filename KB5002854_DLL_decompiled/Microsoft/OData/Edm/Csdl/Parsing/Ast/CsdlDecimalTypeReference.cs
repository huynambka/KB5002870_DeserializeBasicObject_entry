namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlDecimalTypeReference : CsdlPrimitiveTypeReference
{
	public CsdlDecimalTypeReference(int? precision, int? scale, string typeName, bool isNullable, CsdlLocation location)
		: base(EdmPrimitiveTypeKind.Decimal, typeName, isNullable, location)
	{
		base.Precision = precision;
		base.Scale = scale;
	}
}
