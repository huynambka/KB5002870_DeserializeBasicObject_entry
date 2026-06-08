using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectOrdering
{
	private List<QueryObjectOrder> m_ordering;

	public int Count
	{
		get
		{
			if (m_ordering == null)
			{
				return 0;
			}
			return m_ordering.Count;
		}
	}

	public IEnumerator GetEnumerator()
	{
		EnsureObject();
		return m_ordering.GetEnumerator();
	}

	internal void Add(QueryObjectOrder order)
	{
		EnsureObject();
		m_ordering.Add(order);
	}

	private void EnsureObject()
	{
		if (m_ordering == null)
		{
			m_ordering = new List<QueryObjectOrder>();
		}
	}
}
