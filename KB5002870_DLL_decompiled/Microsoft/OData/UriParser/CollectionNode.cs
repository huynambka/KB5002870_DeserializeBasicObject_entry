using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class CollectionNode : QueryNode
{
	public abstract IEdmTypeReference ItemType { get; }

	public abstract IEdmCollectionTypeReference CollectionType { get; }

	public override QueryNodeKind Kind => (QueryNodeKind)InternalKind;
}
