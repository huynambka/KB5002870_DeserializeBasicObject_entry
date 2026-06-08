using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class ConvertNode : SingleValueNode
{
	private readonly SingleValueNode source;

	private readonly IEdmTypeReference typeReference;

	public SingleValueNode Source => source;

	public override IEdmTypeReference TypeReference => typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.Convert;

	public ConvertNode(SingleValueNode source, IEdmTypeReference typeReference)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
		this.source = source;
		this.typeReference = typeReference;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
