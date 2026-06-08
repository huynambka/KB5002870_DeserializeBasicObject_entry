using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmPrimitiveType : IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	EdmPrimitiveTypeKind PrimitiveKind { get; }
}
