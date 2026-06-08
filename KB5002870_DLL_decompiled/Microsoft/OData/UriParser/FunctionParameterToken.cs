namespace Microsoft.OData.UriParser;

internal sealed class FunctionParameterToken : QueryToken
{
	public static FunctionParameterToken[] EmptyParameterList = new FunctionParameterToken[0];

	private readonly string parameterName;

	private readonly QueryToken valueToken;

	public string ParameterName => parameterName;

	public QueryToken ValueToken => valueToken;

	public override QueryTokenKind Kind => QueryTokenKind.FunctionParameter;

	public FunctionParameterToken(string parameterName, QueryToken valueToken)
	{
		this.parameterName = parameterName;
		this.valueToken = valueToken;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
