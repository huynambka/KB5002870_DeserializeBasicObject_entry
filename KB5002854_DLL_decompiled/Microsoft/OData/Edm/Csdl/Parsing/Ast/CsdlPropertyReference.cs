namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlPropertyReference : CsdlElement
{
	private readonly string propertyName;

	public string PropertyName => propertyName;

	public CsdlPropertyReference(string propertyName, CsdlLocation location)
		: base(location)
	{
		this.propertyName = propertyName;
	}
}
