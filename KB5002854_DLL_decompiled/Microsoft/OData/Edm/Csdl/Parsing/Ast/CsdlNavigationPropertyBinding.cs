namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlNavigationPropertyBinding : CsdlElementWithDocumentation
{
	private readonly string path;

	private readonly string target;

	public string Path => path;

	public string Target => target;

	public CsdlNavigationPropertyBinding(string path, string target, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.path = path;
		this.target = target;
	}
}
