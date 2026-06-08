namespace Microsoft.OData.UriParser;

public class NamedFunctionParameterNode : QueryNode
{
	private readonly string name;

	private readonly QueryNode value;

	public string Name => name;

	public QueryNode Value => value;

	public override QueryNodeKind Kind => (QueryNodeKind)InternalKind;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.NamedFunctionParameter;

	public NamedFunctionParameterNode(string name, QueryNode value)
	{
		this.name = name;
		this.value = value;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
