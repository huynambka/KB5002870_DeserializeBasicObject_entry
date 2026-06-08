using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectGroupCalculated : QueryObjectGroupBase
{
	private Expression m_expression;

	internal Expression Expression => m_expression;

	internal QueryObjectGroupCalculated(Expression expression)
	{
		m_expression = expression;
	}
}
