namespace Microsoft.OData.Edm;

public class EdmCollectionTypeReference : EdmTypeReference, IEdmCollectionTypeReference, IEdmTypeReference, IEdmElement
{
	public EdmCollectionTypeReference(IEdmCollectionType collectionType)
		: base(collectionType, GetIsNullable(collectionType))
	{
	}

	private static bool GetIsNullable(IEdmCollectionType collectionType)
	{
		IEdmTypeReference elementType = collectionType.ElementType;
		if (elementType == null)
		{
			return true;
		}
		if (!(elementType is IEdmEntityTypeReference))
		{
			return collectionType.ElementType.IsNullable;
		}
		return true;
	}
}
