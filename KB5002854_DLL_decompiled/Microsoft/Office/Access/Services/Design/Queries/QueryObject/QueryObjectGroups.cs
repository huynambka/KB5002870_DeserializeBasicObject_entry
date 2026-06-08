using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectGroups
{
	private List<QueryObjectGroupBase> m_groups = new List<QueryObjectGroupBase>();

	public int Count => m_groups.Count;

	private IEnumerable<QueryObjectGroupDirect> DirectGroups => m_groups.Where((QueryObjectGroupBase group) => group is QueryObjectGroupDirect).Cast<QueryObjectGroupDirect>();

	private IEnumerable<QueryObjectGroupCalculated> CalculatedGroups => m_groups.Where((QueryObjectGroupBase group) => group is QueryObjectGroupCalculated).Cast<QueryObjectGroupCalculated>();

	public IEnumerator GetEnumerator()
	{
		return m_groups.GetEnumerator();
	}

	internal void Add(QueryObjectGroupBase group)
	{
		m_groups.Add(group);
	}

	internal QueryObjectGroupDirect FindDirectGroup(string sourceName, string fieldName)
	{
		foreach (QueryObjectGroupDirect directGroup in DirectGroups)
		{
			if (sourceName.Equals(directGroup.Source.DisplayName, StringComparison.OrdinalIgnoreCase) && fieldName.Equals(directGroup.Name, StringComparison.OrdinalIgnoreCase))
			{
				return directGroup;
			}
		}
		return null;
	}

	internal QueryObjectGroupCalculated FindCalculatedGroup(Expression expression)
	{
		string b = expression.GetSqlExpression().ToString();
		foreach (QueryObjectGroupCalculated calculatedGroup in CalculatedGroups)
		{
			if (string.Equals(calculatedGroup.Expression.GetSqlExpression().ToString(), b, StringComparison.OrdinalIgnoreCase))
			{
				return calculatedGroup;
			}
		}
		return null;
	}
}
