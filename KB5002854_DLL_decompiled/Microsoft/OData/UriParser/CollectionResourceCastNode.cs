using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CollectionResourceCastNode : CollectionResourceNode
{
	private readonly CollectionResourceNode source;

	private readonly IEdmStructuredTypeReference edmTypeReference;

	private readonly IEdmCollectionTypeReference collectionTypeReference;

	private readonly IEdmNavigationSource navigationSource;

	public CollectionResourceNode Source => source;

	public override IEdmTypeReference ItemType => (IEdmTypeReference)(object)edmTypeReference;

	public override IEdmCollectionTypeReference CollectionType => collectionTypeReference;

	public override IEdmStructuredTypeReference ItemStructuredType => edmTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionResourceCast;

	public CollectionResourceCastNode(CollectionResourceNode source, IEdmStructuredType structuredType)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredType>(structuredType, "structuredType");
		this.source = source;
		edmTypeReference = structuredType.GetTypeReference();
		navigationSource = source.NavigationSource;
		collectionTypeReference = EdmCoreModel.GetCollection((IEdmTypeReference)(object)edmTypeReference);
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
