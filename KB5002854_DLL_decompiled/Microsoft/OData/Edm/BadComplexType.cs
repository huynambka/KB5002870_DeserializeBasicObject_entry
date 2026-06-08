using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadComplexType : BadNamedStructuredType, IEdmComplexType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	public override EdmTypeKind TypeKind => EdmTypeKind.Complex;

	public BadComplexType(string qualifiedName, IEnumerable<EdmError> errors)
		: base(qualifiedName, errors)
	{
	}
}
