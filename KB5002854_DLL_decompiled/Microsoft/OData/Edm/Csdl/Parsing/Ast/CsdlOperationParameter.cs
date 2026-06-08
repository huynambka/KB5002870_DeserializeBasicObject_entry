namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlOperationParameter : CsdlNamedElement
{
	private readonly CsdlTypeReference type;

	public CsdlTypeReference Type => type;

	public CsdlOperationParameter(string name, CsdlTypeReference type, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.type = type;
	}
}
