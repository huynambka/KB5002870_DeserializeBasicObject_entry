namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlBinaryTypeReference : CsdlPrimitiveTypeReference
{
	public CsdlBinaryTypeReference(bool isUnbounded, int? maxLength, string typeName, bool isNullable, CsdlLocation location)
		: base(EdmPrimitiveTypeKind.Binary, typeName, isNullable, location)
	{
		base.IsUnbounded = isUnbounded;
		base.MaxLength = maxLength;
	}
}
