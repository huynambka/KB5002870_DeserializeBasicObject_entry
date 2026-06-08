namespace Microsoft.OData.Edm;

public class EdmComplexTypeReference : EdmTypeReference, IEdmComplexTypeReference, IEdmStructuredTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmComplexTypeReference(IEdmComplexType complexType, bool isNullable)
		: base(complexType, isNullable)
	{
	}
}
