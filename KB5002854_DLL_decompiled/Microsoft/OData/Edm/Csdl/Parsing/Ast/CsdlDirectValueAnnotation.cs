namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlDirectValueAnnotation : CsdlElement
{
	private readonly string namespaceName;

	private readonly string name;

	private readonly string value;

	private readonly bool isAttribute;

	public string NamespaceName => namespaceName;

	public string Name => name;

	public string Value => value;

	public bool IsAttribute => isAttribute;

	public CsdlDirectValueAnnotation(string namespaceName, string name, string value, bool isAttribute, CsdlLocation location)
		: base(location)
	{
		this.namespaceName = namespaceName;
		this.name = name;
		this.value = value;
		this.isAttribute = isAttribute;
	}
}
