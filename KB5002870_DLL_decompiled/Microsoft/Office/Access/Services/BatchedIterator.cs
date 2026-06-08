using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Access.Services;

internal class BatchedIterator<T> : IEnumerable<IEnumerable<T>>, IEnumerable
{
	private class BatchedEnumerator<U> : IEnumerator<IEnumerable<U>>, IDisposable, IEnumerator
	{
		private int m_currentBatch;

		private int m_batchSize;

		private int m_batches;

		private Batch<U> m_current;

		private IList<U> m_items;

		IEnumerable<U> IEnumerator<IEnumerable<U>>.Current => GetCurrent();

		object IEnumerator.Current => GetCurrent();

		public BatchedEnumerator(IList<U> items, int batchSize)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (batchSize <= 0)
			{
				throw new ArgumentOutOfRangeException("batchSize", "batchSize must be greater than 0");
			}
			m_items = items;
			m_batchSize = batchSize;
			m_batches = m_items.Count / batchSize + ((m_items.Count % batchSize > 0) ? 1 : 0);
			Reset();
		}

		private IEnumerable<U> GetCurrent()
		{
			if (m_current == null)
			{
				throw new InvalidOperationException("No current item");
			}
			return m_current;
		}

		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		public bool MoveNext()
		{
			m_currentBatch++;
			if (m_currentBatch >= m_batches)
			{
				m_current = null;
				return false;
			}
			m_current = new Batch<U>(m_items, m_currentBatch * m_batchSize, m_batchSize);
			return true;
		}

		public void Reset()
		{
			m_current = null;
			m_currentBatch = -1;
		}
	}

	private class Batch<V> : IEnumerable<V>, IEnumerable
	{
		private int m_startItem;

		private int m_batchSize;

		private IList<V> m_items;

		public Batch(IList<V> items, int startItem, int batchSize)
		{
			m_items = items;
			m_startItem = startItem;
			m_batchSize = batchSize;
		}

		public IEnumerator<V> GetEnumerator()
		{
			return new BatchEnumerator<V>(m_items, m_startItem, m_batchSize);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private class BatchEnumerator<W> : IEnumerator<W>, IDisposable, IEnumerator
	{
		private int m_startItem;

		private int m_currentItem;

		private int m_batchSize;

		private IList<W> m_items;

		private W m_current;

		private bool m_currentSet;

		W IEnumerator<W>.Current => GetCurrent();

		object IEnumerator.Current => GetCurrent();

		public BatchEnumerator(IList<W> items, int startItem, int batchSize)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			if (batchSize == 0)
			{
				throw new ArgumentOutOfRangeException("batchSize", "batchSize must be greater than 0");
			}
			if (startItem > items.Count)
			{
				throw new ArgumentOutOfRangeException("startItem", "startItem must be an index within the items list");
			}
			m_items = items;
			m_startItem = startItem;
			m_batchSize = batchSize;
			Reset();
		}

		private W GetCurrent()
		{
			if (!m_currentSet)
			{
				throw new InvalidOperationException("No current item");
			}
			return m_current;
		}

		public void Dispose()
		{
			GC.SuppressFinalize(this);
		}

		public bool MoveNext()
		{
			m_currentItem++;
			if (m_currentItem >= m_startItem + m_batchSize || m_currentItem >= m_items.Count)
			{
				return false;
			}
			m_current = m_items[m_currentItem];
			m_currentSet = true;
			return true;
		}

		public void Reset()
		{
			m_currentItem = m_startItem - 1;
			m_current = default(W);
			m_currentSet = false;
		}
	}

	private int m_batchSize;

	private IList<T> m_items;

	public BatchedIterator(IEnumerable<T> items, int batchSize)
	{
		m_batchSize = batchSize;
		m_items = items.ToList();
	}

	public BatchedIterator(IList<T> items, int batchSize)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (batchSize <= 0)
		{
			throw new ArgumentOutOfRangeException("batchSize", "batchSize must be greater than 0");
		}
		m_items = items;
		m_batchSize = batchSize;
	}

	public IEnumerator<IEnumerable<T>> GetEnumerator()
	{
		return new BatchedEnumerator<T>(m_items, m_batchSize);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
