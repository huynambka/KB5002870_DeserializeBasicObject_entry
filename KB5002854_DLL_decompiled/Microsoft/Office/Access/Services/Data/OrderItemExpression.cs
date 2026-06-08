using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Data;

internal class OrderItemExpression : OrderItem
{
	private SqlString expressionSql;

	private Expression expression;

	public Expression Expression => expression;

	public OrderItemExpression(SqlString expressionSql, Expression expression, bool ascending)
	{
		this.expressionSql = expressionSql;
		this.expression = expression;
		base.ascending = ascending;
	}

	public SqlString OrderItemSql()
	{
		return OrderItemSql(string.Empty);
	}

	public override SqlString OrderItemSql(string objectName)
	{
		return expressionSql;
	}
}
