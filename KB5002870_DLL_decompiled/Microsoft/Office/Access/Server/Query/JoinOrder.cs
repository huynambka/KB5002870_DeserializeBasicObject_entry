using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query;

internal class JoinOrder : IEnumerable<QueryObjectJoin>, IEnumerable
{
	private LinkedList<QueryObjectJoin> m_joinOrder;

	public int Count => m_joinOrder.Count;

	internal JoinOrder()
	{
		m_joinOrder = new LinkedList<QueryObjectJoin>();
	}

	public IEnumerator<QueryObjectJoin> GetEnumerator()
	{
		return m_joinOrder.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal bool Contains(QueryObjectJoin join)
	{
		return m_joinOrder.Contains(join);
	}

	internal void Add(QueryObjectJoin join)
	{
		m_joinOrder.AddLast(join);
	}

	internal bool ContainsSource(QueryObjectSource source)
	{
		foreach (QueryObjectJoin item in m_joinOrder)
		{
			if (item.Left == source || item.Right == source)
			{
				return true;
			}
		}
		return false;
	}
}
