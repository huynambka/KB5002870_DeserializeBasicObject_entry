namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlReferentialConstraint : CsdlElementWithDocumentation
{
	private readonly string propertyName;

	private readonly string referencedPropertyName;

	public string PropertyName => propertyName;

	public string ReferencedPropertyName => referencedPropertyName;

	public CsdlReferentialConstraint(string propertyName, string referencedPropertyName, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.propertyName = propertyName;
		this.referencedPropertyName = referencedPropertyName;
	}
}
