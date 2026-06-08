namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDirectValueAnnotation : IEdmNamedElement, IEdmElement
{
	string NamespaceUri { get; }

	object Value { get; }
}
