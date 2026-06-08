namespace Microsoft.OData.UriParser;

public sealed class SearchClause
{
	private readonly SingleValueNode expression;

	public SingleValueNode Expression => expression;

	public SearchClause(SingleValueNode expression)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		this.expression = expression;
	}
}
