using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal sealed class CultureLogState : IEnumerable<CultureMessageItem>, IEnumerable
{
	private List<CultureMessageItem> m_items = new List<CultureMessageItem>();

	internal bool IsEmpty => m_items.Count == 0;

	internal CultureLogState()
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)m_items).GetEnumerator();
	}

	public IEnumerator<CultureMessageItem> GetEnumerator()
	{
		return m_items.GetEnumerator();
	}

	internal void AddItem(CultureMessageItem item)
	{
		m_items.Add(item);
	}
}
