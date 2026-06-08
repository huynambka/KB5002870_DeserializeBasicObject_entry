namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmDirectValueAnnotationBinding
{
	IEdmElement Element { get; }

	string NamespaceUri { get; }

	string Name { get; }

	object Value { get; }
}
