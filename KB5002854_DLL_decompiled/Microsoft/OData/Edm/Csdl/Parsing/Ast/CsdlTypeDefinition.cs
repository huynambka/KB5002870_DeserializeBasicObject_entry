namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlTypeDefinition : CsdlNamedElement
{
	private readonly string underlyingTypeName;

	public string UnderlyingTypeName => underlyingTypeName;

	public CsdlTypeDefinition(string name, string underlyingTypeName, CsdlLocation location)
		: base(name, null, location)
	{
		this.underlyingTypeName = underlyingTypeName;
	}
}
