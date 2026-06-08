using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadCollectionType : BadType, IEdmCollectionType, IEdmType, IEdmElement
{
	private readonly IEdmTypeReference elementType;

	public override EdmTypeKind TypeKind => EdmTypeKind.Collection;

	public IEdmTypeReference ElementType => elementType;

	public BadCollectionType(IEnumerable<EdmError> errors)
		: base(errors)
	{
		elementType = new BadTypeReference(new BadType(errors), isNullable: true);
	}
}
