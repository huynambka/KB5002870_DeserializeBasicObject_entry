namespace Microsoft.OData.Edm;

public class EdmInclude : IEdmInclude
{
	private readonly string alias;

	private readonly string namespaceIncluded;

	public string Alias => alias;

	public string Namespace => namespaceIncluded;

	public EdmInclude(string alias, string namespaceIncluded)
	{
		this.alias = alias;
		this.namespaceIncluded = namespaceIncluded;
	}
}
