using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server;

internal class BlockingEnumerator<T>
{
	private IEnumerable<T> m_sourceEnumerator;

	private LinkedList<T> m_queue;

	public BlockingEnumerator(IEnumerable<T> source)
	{
		if (source == null)
		{
			throw new ArgumentNullException();
		}
		m_sourceEnumerator = source;
	}

	public void PreFetchData()
	{
		m_queue = new LinkedList<T>();
		foreach (T item in m_sourceEnumerator)
		{
			m_queue.AddLast(item);
		}
	}

	public IEnumerable<T> CreateEnumerable()
	{
		foreach (T item in m_queue)
		{
			yield return item;
		}
	}
}
