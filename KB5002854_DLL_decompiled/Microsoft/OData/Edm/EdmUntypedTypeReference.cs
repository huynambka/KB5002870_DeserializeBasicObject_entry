namespace Microsoft.OData.Edm;

public class EdmUntypedTypeReference : EdmTypeReference, IEdmUntypedTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmUntypedTypeReference(IEdmUntypedType definition)
		: base(definition, isNullable: true)
	{
	}
}
