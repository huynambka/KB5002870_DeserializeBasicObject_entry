using System.Collections;

namespace Microsoft.SharePoint;

internal class SPEntityInstanceEnumerator : IEnumerator
{
	private int m_index;

	private SPListItemCollection m_itemcoll;

	object IEnumerator.Current
	{
		get
		{
			int index = m_itemcoll.EntityRowOrdering[m_index];
			object[] entityRow = m_itemcoll.EntityTable[index];
			return new SPListItem(m_itemcoll, entityRow, m_itemcoll.m_dictColumnsUsed, m_index);
		}
	}

	internal SPEntityInstanceEnumerator(SPListItemCollection itemcoll)
	{
		m_itemcoll = itemcoll;
		m_index = -1;
	}

	bool IEnumerator.MoveNext()
	{
		m_index++;
		if (m_index >= m_itemcoll.Count)
		{
			return false;
		}
		return true;
	}

	void IEnumerator.Reset()
	{
		m_index = -1;
	}
}
