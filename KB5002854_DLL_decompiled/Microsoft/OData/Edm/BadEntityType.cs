using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

internal class BadEntityType : BadNamedStructuredType, IEdmEntityType, IEdmStructuredType, IEdmSchemaType, IEdmSchemaElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmType, IEdmElement
{
	public IEnumerable<IEdmStructuralProperty> DeclaredKey => null;

	public override EdmTypeKind TypeKind => EdmTypeKind.Entity;

	public bool HasStream => false;

	public BadEntityType(string qualifiedName, IEnumerable<EdmError> errors)
		: base(qualifiedName, errors)
	{
	}
}
