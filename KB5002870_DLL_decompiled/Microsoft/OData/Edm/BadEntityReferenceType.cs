using System.Collections.Generic;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm;

internal class BadEntityReferenceType : BadType, IEdmEntityReferenceType, IEdmType, IEdmElement
{
	private readonly IEdmEntityType entityType;

	public override EdmTypeKind TypeKind => EdmTypeKind.EntityReference;

	public IEdmEntityType EntityType => entityType;

	public BadEntityReferenceType(IEnumerable<EdmError> errors)
		: base(errors)
	{
		entityType = new BadEntityType(string.Empty, base.Errors);
	}
}
