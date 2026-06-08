namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlUntypedTypeReference : CsdlNamedTypeReference
{
	public CsdlUntypedTypeReference(string typeName, CsdlLocation location)
		: base(typeName, isNullable: true, location)
	{
	}
}
