namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlStringTypeReference : CsdlPrimitiveTypeReference
{
	public CsdlStringTypeReference(bool isUnbounded, int? maxLength, bool? isUnicode, string typeName, bool isNullable, CsdlLocation location)
		: base(EdmPrimitiveTypeKind.String, typeName, isNullable, location)
	{
		base.IsUnbounded = isUnbounded;
		base.MaxLength = maxLength;
		base.IsUnicode = isUnicode;
	}
}
