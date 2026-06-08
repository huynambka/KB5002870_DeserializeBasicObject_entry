using System.Collections;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObjectOrdering : QueryObjectElementContainer
{
	private const int EstimateSortField = 100;

	private const int InitialCapacity = 3;

	private ArrayList m_ordering;

	public override int Count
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

	public override IEnumerator GetEnumerator()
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
			m_ordering = new ArrayList(3);
		}
	}
}
