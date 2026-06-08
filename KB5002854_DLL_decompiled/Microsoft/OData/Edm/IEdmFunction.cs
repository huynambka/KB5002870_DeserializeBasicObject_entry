using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmFunction : IEdmOperation, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	bool IsComposable { get; }
}
