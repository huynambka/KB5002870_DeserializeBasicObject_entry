using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CountNode : SingleValueNode
{
	private readonly CollectionNode source;

	public CollectionNode Source => source;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)EdmCoreModel.Instance.GetInt64(false);

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.Count;

	public CountNode(CollectionNode source)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
