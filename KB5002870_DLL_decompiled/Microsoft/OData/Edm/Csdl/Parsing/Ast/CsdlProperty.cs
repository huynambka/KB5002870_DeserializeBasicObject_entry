namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlProperty : CsdlNamedElement
{
	private readonly CsdlTypeReference type;

	private readonly string defaultValue;

	public CsdlTypeReference Type => type;

	public string DefaultValue => defaultValue;

	public CsdlProperty(string name, CsdlTypeReference type, string defaultValue, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.type = type;
		this.defaultValue = defaultValue;
	}
}
