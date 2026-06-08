namespace Microsoft.OData.Edm;

public class EdmEntityReferenceTypeReference : EdmTypeReference, IEdmEntityReferenceTypeReference, IEdmTypeReference, IEdmElement
{
	public IEdmEntityReferenceType EntityReferenceDefinition => (IEdmEntityReferenceType)base.Definition;

	public EdmEntityReferenceTypeReference(IEdmEntityReferenceType entityReferenceType, bool isNullable)
		: base(entityReferenceType, isNullable)
	{
	}
}
