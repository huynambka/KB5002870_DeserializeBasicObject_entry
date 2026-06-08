namespace Microsoft.OData.Edm;

public class EdmPrimitiveTypeReference : EdmTypeReference, IEdmPrimitiveTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmPrimitiveTypeReference(IEdmPrimitiveType definition, bool isNullable)
		: base(definition, isNullable)
	{
	}
}
