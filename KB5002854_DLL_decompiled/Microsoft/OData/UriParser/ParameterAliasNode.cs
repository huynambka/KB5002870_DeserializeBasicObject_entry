using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public class ParameterAliasNode : SingleValueNode
{
	private readonly IEdmTypeReference typeReference;

	public string Alias { get; private set; }

	public override IEdmTypeReference TypeReference => typeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.ParameterAlias;

	public ParameterAliasNode(string alias, IEdmTypeReference typeReference)
	{
		Alias = alias;
		this.typeReference = typeReference;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
