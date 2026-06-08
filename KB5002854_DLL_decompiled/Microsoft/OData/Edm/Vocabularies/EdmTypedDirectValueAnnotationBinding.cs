namespace Microsoft.OData.Edm.Vocabularies;

public class EdmTypedDirectValueAnnotationBinding<T> : EdmNamedElement, IEdmDirectValueAnnotationBinding
{
	private readonly IEdmElement element;

	private readonly T value;

	public IEdmElement Element => element;

	public string NamespaceUri => "http://schemas.microsoft.com/ado/2011/04/edm/internal";

	public object Value => value;

	public EdmTypedDirectValueAnnotationBinding(IEdmElement element, T value)
		: base(ExtensionMethods.TypeName<T>.LocalName)
	{
		this.element = element;
		this.value = value;
	}
}
