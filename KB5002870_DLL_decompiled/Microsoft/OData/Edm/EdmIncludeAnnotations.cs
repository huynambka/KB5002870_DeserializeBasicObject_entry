namespace Microsoft.OData.Edm;

public class EdmIncludeAnnotations : IEdmIncludeAnnotations
{
	private readonly string termNamespace;

	private readonly string qualifier;

	private readonly string targetNamespace;

	public string TermNamespace => termNamespace;

	public string Qualifier => qualifier;

	public string TargetNamespace => targetNamespace;

	public EdmIncludeAnnotations(string termNamespace, string qualifier, string targetNamespace)
	{
		this.termNamespace = termNamespace;
		this.qualifier = qualifier;
		this.targetNamespace = targetNamespace;
	}
}
