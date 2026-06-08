using System;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectCalculation : QueryObjectFieldElement
{
	private string m_name;

	private QueryExpression m_queryExpression;

	internal QueryExpression Expression => m_queryExpression;

	internal override string QualifiedName => m_name;

	internal QueryObjectCalculation(string name, string expression)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrEmpty(expression))
		{
			throw new ArgumentNullException("expression");
		}
		m_name = name;
		m_queryExpression = new QueryExpression(expression);
	}
}
