using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class SingleValueOpenPropertyAccessNode : SingleValueNode
{
	private readonly SingleValueNode source;

	private readonly string name;

	public SingleValueNode Source => source;

	public string Name => name;

	public override IEdmTypeReference TypeReference => null;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SingleValueOpenPropertyAccess;

	public SingleValueOpenPropertyAccessNode(SingleValueNode source, string openPropertyName)
	{
		ExceptionUtils.CheckArgumentNotNull(source, "source");
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(openPropertyName, "openPropertyName");
		name = openPropertyName;
		this.source = source;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
