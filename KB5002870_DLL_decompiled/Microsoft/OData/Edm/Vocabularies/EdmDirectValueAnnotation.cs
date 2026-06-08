namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDirectValueAnnotation : EdmNamedElement, IEdmDirectValueAnnotation, IEdmNamedElement, IEdmElement
{
	private readonly object value;

	private readonly string namespaceUri;

	public string NamespaceUri => namespaceUri;

	public object Value => value;

	public EdmDirectValueAnnotation(string namespaceUri, string name, object value)
		: this(namespaceUri, name)
	{
		EdmUtil.CheckArgumentNull(value, "value");
		this.value = value;
	}

	internal EdmDirectValueAnnotation(string namespaceUri, string name)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(namespaceUri, "namespaceUri");
		this.namespaceUri = namespaceUri;
	}
}
