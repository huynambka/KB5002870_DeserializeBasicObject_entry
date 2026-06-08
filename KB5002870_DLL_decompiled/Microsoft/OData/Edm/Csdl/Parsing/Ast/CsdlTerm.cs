namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlTerm : CsdlNamedElement
{
	private readonly CsdlTypeReference type;

	private readonly string appliesTo;

	private readonly string defaultValue;

	public CsdlTypeReference Type => type;

	public string AppliesTo => appliesTo;

	public string DefaultValue => defaultValue;

	public CsdlTerm(string name, CsdlTypeReference type, string appliesTo, string defaultValue, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.type = type;
		this.appliesTo = appliesTo;
		this.defaultValue = defaultValue;
	}
}
