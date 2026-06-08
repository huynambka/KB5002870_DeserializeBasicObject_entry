using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class SingleValueNode : QueryNode
{
	public abstract IEdmTypeReference TypeReference { get; }

	public override QueryNodeKind Kind => (QueryNodeKind)InternalKind;
}
