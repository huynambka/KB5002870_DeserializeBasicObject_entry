using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectAstContainer : IEnumerable<QueryExpression>, IEnumerable
{
	private const int DefaultRestrictionCount = 3;

	private IList<QueryExpression> m_expressions = new List<QueryExpression>(3);

	internal int Count => m_expressions.Count;

	public IEnumerator<QueryExpression> GetEnumerator()
	{
		return m_expressions.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void Clear()
	{
		m_expressions.Clear();
	}

	internal void Add(AbstractSyntaxTreeNode astNode)
	{
		if (astNode == null)
		{
			throw new ArgumentNullException("astNode");
		}
		m_expressions.Add(new QueryExpression(astNode));
	}

	internal void Remove(AbstractSyntaxTreeNode astNode)
	{
		if (astNode == null)
		{
			throw new ArgumentNullException("astNode");
		}
		QueryExpression item = m_expressions.Single((QueryExpression expression) => expression.AstExpression == astNode);
		m_expressions.Remove(item);
	}
}
