namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectOrder
{
	private QueryObjectOutputBase m_orderElement;

	private bool m_ascending;

	private string m_expressionAxl;

	internal QueryObjectOutputBase OrderElement => m_orderElement;

	internal bool Ascending => m_ascending;

	internal string ExpressionAxl => m_expressionAxl;

	internal QueryObjectOrder(QueryObjectOutputBase output, bool ascending)
	{
		m_orderElement = output;
		m_ascending = ascending;
	}

	internal QueryObjectOrder(QueryObjectOutputBase output, string expressionAxl, bool ascending)
		: this(output, ascending)
	{
		m_expressionAxl = expressionAxl;
	}
}
