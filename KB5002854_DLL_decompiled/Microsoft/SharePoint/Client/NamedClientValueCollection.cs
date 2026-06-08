using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

public sealed class NamedClientValueCollection : IEnumerable<ClientValue>, IEnumerable
{
	private IDictionary<string, ClientValue> m_values;

	public IEnumerable<string> Keys => m_values.Keys;

	internal NamedClientValueCollection(IDictionary<string, ClientValue> values)
	{
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		m_values = values;
	}

	IEnumerator<ClientValue> IEnumerable<ClientValue>.GetEnumerator()
	{
		return m_values.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_values.Values.GetEnumerator();
	}

	public bool TryGetValue(string name, out ClientValue value)
	{
		return m_values.TryGetValue(name, out value);
	}

	public bool ContainsKey(string name)
	{
		return m_values.ContainsKey(name);
	}
}
