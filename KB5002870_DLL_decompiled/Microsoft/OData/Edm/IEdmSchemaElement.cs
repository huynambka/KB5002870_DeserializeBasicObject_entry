using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmSchemaElement : IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	EdmSchemaElementKind SchemaElementKind { get; }

	string Namespace { get; }
}
