using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmEntityContainerElement : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	EdmContainerElementKind ContainerElementKind { get; }

	IEdmEntityContainer Container { get; }
}
