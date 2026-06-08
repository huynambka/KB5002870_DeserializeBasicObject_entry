namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDirectValueAnnotationBinding : IEdmDirectValueAnnotationBinding
{
	private readonly IEdmElement element;

	private readonly string namespaceUri;

	private readonly string name;

	private readonly object value;

	public IEdmElement Element => element;

	public string NamespaceUri => namespaceUri;

	public string Name => name;

	public object Value => value;

	public EdmDirectValueAnnotationBinding(IEdmElement element, string namespaceUri, string name, object value)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(namespaceUri, "namespaceUri");
		EdmUtil.CheckArgumentNull(name, "name");
		this.element = element;
		this.namespaceUri = namespaceUri;
		this.name = name;
		this.value = value;
	}

	public EdmDirectValueAnnotationBinding(IEdmElement element, string namespaceUri, string name)
	{
		EdmUtil.CheckArgumentNull(element, "element");
		EdmUtil.CheckArgumentNull(namespaceUri, "namespaceUri");
		EdmUtil.CheckArgumentNull(name, "name");
		this.element = element;
		this.namespaceUri = namespaceUri;
		this.name = name;
	}
}
