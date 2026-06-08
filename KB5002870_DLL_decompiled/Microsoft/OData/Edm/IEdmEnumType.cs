using System.Collections.Generic;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public interface IEdmEnumType : IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	IEdmPrimitiveType UnderlyingType { get; }

	IEnumerable<IEdmEnumMember> Members { get; }

	bool IsFlags { get; }
}
