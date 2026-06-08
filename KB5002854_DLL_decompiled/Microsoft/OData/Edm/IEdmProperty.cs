using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmProperty : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	EdmPropertyKind PropertyKind { get; }

	IEdmTypeReference Type { get; }

	IEdmStructuredType DeclaringType { get; }
}
