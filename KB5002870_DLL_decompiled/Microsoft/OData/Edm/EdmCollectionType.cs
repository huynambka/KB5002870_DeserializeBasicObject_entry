namespace Microsoft.OData.Edm;

public class EdmCollectionType : EdmType, IEdmCollectionType, IEdmType, IEdmElement
{
	private readonly IEdmTypeReference elementType;

	public override EdmTypeKind TypeKind => EdmTypeKind.Collection;

	public IEdmTypeReference ElementType => elementType;

	public EdmCollectionType(IEdmTypeReference elementType)
	{
		EdmUtil.CheckArgumentNull(elementType, "elementType");
		this.elementType = elementType;
	}
}
