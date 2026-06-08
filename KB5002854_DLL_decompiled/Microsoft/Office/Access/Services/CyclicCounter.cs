using System.Collections;

namespace Microsoft.Office.Access.Services;

internal sealed class CyclicCounter
{
	private BitArray m_bits;

	private int m_head;

	private int m_tail;

	private int m_trueCount;

	private LockInfo m_lock = new LockInfo();

	internal int TrueCount => m_trueCount;

	private bool IsFull => (m_tail + 1) % m_bits.Count == m_head;

	internal CyclicCounter(int occurrences)
	{
		m_bits = new BitArray(occurrences + 1);
	}

	internal void Push(bool occurrence)
	{
		ExcelServerLock.TryEnter(m_lock);
		try
		{
			if (IsFull && Pop())
			{
				m_trueCount--;
			}
			m_bits[m_tail] = occurrence;
			m_tail = (m_tail + 1) % m_bits.Count;
			if (occurrence)
			{
				m_trueCount++;
			}
		}
		finally
		{
			ExcelServerLock.Exit(m_lock);
		}
	}

	private bool Pop()
	{
		bool result = m_bits[m_head];
		m_bits[m_head] = false;
		m_head = (m_head + 1) % m_bits.Count;
		m_trueCount--;
		return result;
	}
}
