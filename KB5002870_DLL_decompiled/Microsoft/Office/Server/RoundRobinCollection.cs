using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Server;

internal sealed class RoundRobinCollection<T> : IEnumerable<T>, IEnumerable where T : class
{
	private static int s_Version;

	private int m_Version;

	private List<T> m_Addresses;

	private int m_AddressIndex;

	private object m_WriterLock = new object();

	public int Version => m_Version;

	internal RoundRobinCollection(IEnumerable<T> addresses)
	{
		m_AddressIndex = 0;
		Update(addresses);
	}

	public T Next()
	{
		List<T> addresses = m_Addresses;
		if (addresses.Count == 0)
		{
			return null;
		}
		checked
		{
			m_AddressIndex++;
			if (addresses.Count <= m_AddressIndex)
			{
				m_AddressIndex = 0;
			}
			return addresses[m_AddressIndex];
		}
	}

	internal void Update(IEnumerable<T> addresses)
	{
		if (addresses == null)
		{
			throw new ArgumentNullException("addresses");
		}
		lock (m_WriterLock)
		{
			ICollection<T> collection = addresses as ICollection<T>;
			if (m_Addresses != null && collection != null && collection.Count == m_Addresses.Count)
			{
				bool flag = false;
				int num = 0;
				foreach (T address in addresses)
				{
					if (!m_Addresses.Contains(address))
					{
						flag = true;
						break;
					}
					num = checked(num + 1);
				}
				if (!flag && num == m_Addresses.Count)
				{
					return;
				}
			}
			List<T> addresses2 = new List<T>(addresses);
			m_Addresses = addresses2;
			m_Version = Interlocked.Increment(ref s_Version);
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		return m_Addresses.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
