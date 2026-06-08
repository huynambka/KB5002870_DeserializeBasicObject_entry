namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlNamedElement : CsdlElementWithDocumentation
{
	private readonly string name;

	public string Name => name;

	protected CsdlNamedElement(string name, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.name = name;
	}
}
