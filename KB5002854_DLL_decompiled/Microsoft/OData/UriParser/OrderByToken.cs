using System;

namespace Microsoft.OData.UriParser;

internal sealed class OrderByToken : QueryToken
{
	private readonly OrderByDirection direction;

	private readonly QueryToken expression;

	public override QueryTokenKind Kind => QueryTokenKind.OrderBy;

	public OrderByDirection Direction => direction;

	public QueryToken Expression => expression;

	public OrderByToken(QueryToken expression, OrderByDirection direction)
	{
		ExceptionUtils.CheckArgumentNotNull(expression, "expression");
		this.expression = expression;
		this.direction = direction;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		throw new NotImplementedException();
	}
}
