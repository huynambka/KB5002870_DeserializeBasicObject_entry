using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleResourceCastNode : SingleResourceNode
{
	private readonly SingleResourceNode source;

	private readonly IEdmStructuredTypeReference structuredTypeReference;

	private readonly IEdmNavigationSource navigationSource;

	public SingleResourceNode Source => source;

	public override IEdmTypeReference TypeReference => (IEdmTypeReference)(object)structuredTypeReference;

	public override IEdmNavigationSource NavigationSource => navigationSource;

	public override IEdmStructuredTypeReference StructuredTypeReference => structuredTypeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleResourceCast;

	public SingleResourceCastNode(SingleResourceNode source, IEdmStructuredType structuredType)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuredType>(structuredType, "structuredType");
		this.source = source;
		navigationSource = source?.NavigationSource;
		structuredTypeReference = structuredType.GetTypeReference();
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
