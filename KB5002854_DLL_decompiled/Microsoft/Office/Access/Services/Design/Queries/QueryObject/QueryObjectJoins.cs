using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectJoins
{
	private List<QueryObjectJoinTreeNode> m_joins;

	private bool m_outerJoinsExist;

	public int Count
	{
		get
		{
			if (m_joins == null)
			{
				return 0;
			}
			return m_joins.Count;
		}
	}

	public QueryObjectJoinTreeNode this[int index] => m_joins[index];

	internal bool OuterJoinsExist
	{
		get
		{
			return m_outerJoinsExist;
		}
		set
		{
			m_outerJoinsExist = value;
		}
	}

	public IEnumerator GetEnumerator()
	{
		EnsureObject();
		return m_joins.GetEnumerator();
	}

	public QueryObjectJoinTreeNode Single()
	{
		return m_joins[0];
	}

	internal void Add(QueryObjectJoinTreeNode join)
	{
		EnsureObject();
		m_joins.Add(join);
	}

	internal void Remove(QueryObjectJoinTreeNode join)
	{
		EnsureObject();
		m_joins.Remove(join);
	}

	private void EnsureObject()
	{
		if (m_joins == null)
		{
			m_joins = new List<QueryObjectJoinTreeNode>();
		}
	}
}
