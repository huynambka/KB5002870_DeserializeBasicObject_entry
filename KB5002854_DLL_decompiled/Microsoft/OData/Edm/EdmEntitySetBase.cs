namespace Microsoft.OData.Edm;

public abstract class EdmEntitySetBase : EdmNavigationSource, IEdmEntitySetBase, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly IEdmCollectionType type;

	public override IEdmType Type => type;

	protected EdmEntitySetBase(string name, IEdmEntityType elementType)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(elementType, "elementType");
		type = new EdmCollectionType(new EdmEntityTypeReference(elementType, isNullable: false));
	}
}
