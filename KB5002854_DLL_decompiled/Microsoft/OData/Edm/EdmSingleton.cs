using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm;

public class EdmSingleton : EdmNavigationSource, IEdmSingleton, IEdmEntityContainerElement, IEdmVocabularyAnnotatable, IEdmNavigationSource, IEdmNamedElement, IEdmElement
{
	private readonly IEdmEntityContainer container;

	private readonly IEdmEntityType entityType;

	private IEdmPathExpression path;

	public EdmContainerElementKind ContainerElementKind => EdmContainerElementKind.Singleton;

	public IEdmEntityContainer Container => container;

	public override IEdmType Type => entityType;

	public override IEdmPathExpression Path => path;

	public EdmSingleton(IEdmEntityContainer container, string name, IEdmEntityType entityType)
		: base(name)
	{
		EdmUtil.CheckArgumentNull(container, "container");
		EdmUtil.CheckArgumentNull(entityType, "entityType");
		this.container = container;
		this.entityType = entityType;
		path = new EdmPathExpression(name);
	}
}
