using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectOutputCalculated : QueryObjectOutputBase
{
	private Expression m_expression;

	private string m_alias;

	internal Expression Expression => m_expression;

	internal string Alias => m_alias;

	internal override string DisplayName => m_alias;

	internal QueryObjectOutputCalculated(Expression expression, string alias)
	{
		m_alias = alias;
		m_expression = expression;
	}

	internal QueryObjectOutputCalculated(Expression expression)
	{
		m_expression = expression;
	}
}
