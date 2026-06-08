using System;
using System.Collections;
using System.Threading;

namespace Microsoft.SharePoint.Portal.Collections;

internal abstract class CachedCollectionBase : ICollection, IEnumerable
{
	private static int s_Version;

	private object[] m_CommittedList;

	private ICollection m_InnerList;

	private int m_Version;

	protected ICollection InnerList => m_InnerList;

	public virtual int Version => m_Version;

	public int Count => m_CommittedList.Length;

	public bool IsSynchronized => m_InnerList.IsSynchronized;

	public object SyncRoot => m_InnerList.SyncRoot;

	public CachedCollectionBase(ICollection collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException();
		}
		m_CommittedList = new object[0];
		m_InnerList = collection;
	}

	protected void Commit()
	{
		lock (m_InnerList.SyncRoot)
		{
			object[] array = new object[m_InnerList.Count];
			m_InnerList.CopyTo(array, 0);
			m_CommittedList = array;
			m_Version = Interlocked.Increment(ref s_Version);
		}
	}

	public IEnumerator GetEnumerator()
	{
		return m_CommittedList.GetEnumerator();
	}

	public void CopyTo(Array array, int index)
	{
		object[] committedList = m_CommittedList;
		committedList.CopyTo(array, index);
	}
}
