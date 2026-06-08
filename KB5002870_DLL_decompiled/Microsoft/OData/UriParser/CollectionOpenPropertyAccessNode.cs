using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CollectionOpenPropertyAccessNode : CollectionNode
{
	private readonly SingleValueNode source;

	private readonly string name;

	public SingleValueNode Source => source;

	public string Name => name;

	public override IEdmTypeReference ItemType => null;

	public override IEdmCollectionTypeReference CollectionType => null;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.CollectionOpenPropertyAccess;

	public CollectionOpenPropertyAccessNode(SingleValueNode source, string openPropertyName)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentNotNull(openPropertyName, "openPropertyName");
		this.source = source;
		name = openPropertyName;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
