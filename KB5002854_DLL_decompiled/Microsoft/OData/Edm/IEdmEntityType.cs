using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmEntityType : IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	IEnumerable<IEdmStructuralProperty> DeclaredKey { get; }

	bool HasStream { get; }
}
