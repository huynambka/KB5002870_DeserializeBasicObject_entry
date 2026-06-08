namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlPrimitiveTypeReference : CsdlNamedTypeReference
{
	private readonly EdmPrimitiveTypeKind kind;

	public EdmPrimitiveTypeKind Kind => kind;

	public CsdlPrimitiveTypeReference(EdmPrimitiveTypeKind kind, string typeName, bool isNullable, CsdlLocation location)
		: base(typeName, isNullable, location)
	{
		this.kind = kind;
	}
}
