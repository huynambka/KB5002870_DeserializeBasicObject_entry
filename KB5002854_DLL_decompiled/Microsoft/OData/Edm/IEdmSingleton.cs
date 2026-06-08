using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmSingleton : IEdmEntityContainerElement, IEdmVocabularyAnnotatable, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
}
