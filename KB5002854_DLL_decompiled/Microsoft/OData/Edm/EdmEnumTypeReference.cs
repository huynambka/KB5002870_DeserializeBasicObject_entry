namespace Microsoft.OData.Edm;

public class EdmEnumTypeReference : EdmTypeReference, IEdmEnumTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmEnumTypeReference(IEdmEnumType enumType, bool isNullable)
		: base(enumType, isNullable)
	{
	}
}
