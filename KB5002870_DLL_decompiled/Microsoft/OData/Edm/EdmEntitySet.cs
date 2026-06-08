using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmEntitySet : EdmEntitySetBase, IEdmEntitySet, IEdmEntitySetBase, IEdmNavigationSource, IEdmEntityContainerElement, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
{
	private readonly IEdmEntityContainer container;

	private readonly IEdmCollectionType type;

	private IEdmPathExpression path;

	public EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.EntitySet;

	public IEdmEntityContainer Container => container;

	public override IEdmType Type => type;

	public override IEdmPathExpression Path => path;

	public EdmEntitySet(IEdmEntityContainer container, string name, IEdmEntityType elementType)
		: base(name, elementType)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		this.container = container;
		type = new EdmCollectionType(new EdmEntityTypeReference(elementType, isNullable: false));
		path = new EdmPathExpression(this.container.FullName() + "." + base.Name);
	}
}
