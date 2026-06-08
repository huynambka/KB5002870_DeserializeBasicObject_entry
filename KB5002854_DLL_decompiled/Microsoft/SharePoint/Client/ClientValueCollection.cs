using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

public sealed class ClientValueCollection : IEnumerable<ClientValue>, IEnumerable
{
	private ProxyContext m_proxyContext;

	private List<ClientValue> m_values;

	private List<bool> m_hasValues;

	public ProxyContext ProxyContext => m_proxyContext;

	public ClientValue this[int index] => m_values[index];

	public int Count => m_values.Count;

	internal ClientValueCollection(ProxyContext proxyContext)
	{
		if (proxyContext == null)
		{
			throw new ArgumentNullException("proxyContext");
		}
		m_proxyContext = proxyContext;
		m_values = new List<ClientValue>();
		m_hasValues = new List<bool>();
	}

	internal bool HasExplictValue(int index)
	{
		if (index >= 0 && index < m_hasValues.Count)
		{
			return m_hasValues[index];
		}
		return false;
	}

	IEnumerator<ClientValue> IEnumerable<ClientValue>.GetEnumerator()
	{
		return m_values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_values.GetEnumerator();
	}

	internal void Set(int index, ClientValue value)
	{
		if (index < Count)
		{
			m_values[index] = value;
			m_hasValues[index] = true;
			return;
		}
		int num = index - Count;
		for (int i = 0; i < num; i++)
		{
			m_values.Add(new DefaultClientValue(m_proxyContext));
			m_hasValues.Add(item: false);
		}
		m_values.Add(value);
		m_hasValues.Add(item: true);
	}

	internal void InsertAtBegin(ClientValue value)
	{
		m_values.Insert(0, value);
		m_hasValues.Insert(0, item: true);
	}

	public ClientValue GetItemAtIndexOrDefaultValue(int index)
	{
		if (index < m_values.Count)
		{
			return m_values[index];
		}
		return new DefaultClientValue(m_proxyContext);
	}
}
