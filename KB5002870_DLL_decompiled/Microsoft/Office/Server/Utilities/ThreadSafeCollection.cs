using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server.Utilities;

internal abstract class ThreadSafeCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable
{
	private ISPReaderWriterLock m_lock;

	private ICollection<T> m_collection;

	protected ICollection<T> Collection => m_collection;

	public int Count
	{
		get
		{
			int cElements = 0;
			PerformReadOperation(delegate
			{
				cElements = Collection.Count;
			});
			return cElements;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			bool fReadOnly = false;
			PerformReadOperation(delegate
			{
				fReadOnly = Collection.IsReadOnly;
			});
			return fReadOnly;
		}
	}

	public ThreadSafeCollection(ICollection<T> collection)
		: this(collection, -1)
	{
	}

	public ThreadSafeCollection(ICollection<T> collection, int timeOut)
	{
		m_collection = collection;
		m_lock = SPReaderWriterLock.Create(GetType().Name, SPReaderWriterLock.DefaultUlsCategory, timeOut, LockRecursionPolicy.NoRecursion);
	}

	public void Dispose()
	{
		if (m_lock != null)
		{
			m_lock.Dispose();
			m_lock = null;
		}
	}

	protected void PerformReadOperation(Action op)
	{
		using (m_lock.AcquireReaderLock())
		{
			op();
		}
	}

	protected void PerformWriteOperation(Action op)
	{
		using (m_lock.AcquireWriterLock())
		{
			op();
		}
	}

	public void Add(T value)
	{
		PerformWriteOperation(delegate
		{
			Collection.Add(value);
		});
	}

	public void Clear()
	{
		PerformWriteOperation(delegate
		{
			Collection.Clear();
		});
	}

	public bool Contains(T value)
	{
		bool fContains = false;
		PerformReadOperation(delegate
		{
			fContains = Collection.Contains(value);
		});
		return fContains;
	}

	public void CopyTo(T[] array, int index)
	{
		PerformReadOperation(delegate
		{
			Collection.CopyTo(array, index);
		});
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IEnumerator enumerator = null;
		PerformReadOperation(delegate
		{
			enumerator = ((IEnumerable)Collection).GetEnumerator();
		});
		return enumerator;
	}

	public IEnumerator<T> GetEnumerator()
	{
		IEnumerator<T> enumerator = null;
		PerformReadOperation(delegate
		{
			enumerator = Collection.GetEnumerator();
		});
		return enumerator;
	}

	public bool Remove(T value)
	{
		bool fRemoved = false;
		PerformWriteOperation(delegate
		{
			fRemoved = Collection.Remove(value);
		});
		return fRemoved;
	}
}
