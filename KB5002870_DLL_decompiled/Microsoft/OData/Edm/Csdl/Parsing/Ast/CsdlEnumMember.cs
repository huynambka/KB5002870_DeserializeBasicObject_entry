namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEnumMember : CsdlNamedElement
{
	public long? Value { get; set; }

	public CsdlEnumMember(string name, long? value, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		Value = value;
	}
}
