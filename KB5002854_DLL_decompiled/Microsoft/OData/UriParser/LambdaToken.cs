namespace Microsoft.OData.UriParser;

internal abstract class LambdaToken : QueryToken
{
	private readonly QueryToken parent;

	private readonly string parameter;

	private readonly QueryToken expression;

	public QueryToken Parent => parent;

	public QueryToken Expression => expression;

	public string Parameter => parameter;

	protected LambdaToken(QueryToken expression, string parameter, QueryToken parent)
	{
		this.expression = expression;
		this.parameter = parameter;
		this.parent = parent;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
