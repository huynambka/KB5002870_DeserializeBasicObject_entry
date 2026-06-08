namespace Microsoft.OData.UriParser;

internal sealed class RangeVariableToken : QueryToken
{
	private readonly string name;

	public override QueryTokenKind Kind => QueryTokenKind.RangeVariable;

	public string Name => name;

	public RangeVariableToken(string name)
	{
		ExceptionUtils.CheckArgumentNotNull(name, "visitor");
		this.name = name;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
