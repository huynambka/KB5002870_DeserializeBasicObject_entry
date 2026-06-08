namespace Microsoft.OData.Edm;

public class EdmEntityTypeReference : EdmTypeReference, IEdmEntityTypeReference, IEdmStructuredTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmEntityTypeReference(IEdmEntityType entityType, bool isNullable)
		: base(entityType, isNullable)
	{
	}
}
