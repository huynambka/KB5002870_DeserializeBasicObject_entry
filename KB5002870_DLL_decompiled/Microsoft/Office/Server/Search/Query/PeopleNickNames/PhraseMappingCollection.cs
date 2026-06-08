using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal sealed class PhraseMappingCollection : IEnumerable
{
	internal Dictionary<string, List<string>> m_phraseMappingCollection;

	public int Count => m_phraseMappingCollection.Count;

	public List<string> this[string key]
	{
		get
		{
			if (ContainsKey(key))
			{
				return m_phraseMappingCollection[key];
			}
			return null;
		}
		set
		{
			try
			{
				if (value != null)
				{
					Insert(key, ref value);
				}
			}
			catch
			{
			}
		}
	}

	public PhraseMappingCollection()
	{
		m_phraseMappingCollection = new Dictionary<string, List<string>>();
	}

	public void Clear()
	{
		m_phraseMappingCollection.Clear();
	}

	public bool ContainsKey(string key)
	{
		if (!string.IsNullOrEmpty(key))
		{
			key = key.Trim().ToUpperInvariant();
			if (m_phraseMappingCollection.ContainsKey(key))
			{
				return true;
			}
		}
		return false;
	}

	public void Insert(string key, ref List<string> value)
	{
		if (string.IsNullOrEmpty(key) || value == null || value.Count == 0)
		{
			return;
		}
		key = key.Trim().ToUpperInvariant();
		if (m_phraseMappingCollection.ContainsKey(key))
		{
			List<string> list = m_phraseMappingCollection[key];
			if (list != null)
			{
				list.AddRange(value);
			}
			else
			{
				m_phraseMappingCollection[key] = value;
			}
		}
		else
		{
			m_phraseMappingCollection[key] = value;
		}
	}

	public void Insert(string key, string value)
	{
		if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
		{
			return;
		}
		key = key.Trim().ToUpperInvariant();
		if (m_phraseMappingCollection.ContainsKey(key))
		{
			List<string> list = m_phraseMappingCollection[key];
			if (list != null)
			{
				list.Add(value);
				return;
			}
			m_phraseMappingCollection[key] = new List<string> { value };
		}
		else
		{
			m_phraseMappingCollection[key] = new List<string> { value };
		}
	}

	public IEnumerator GetEnumerator()
	{
		return m_phraseMappingCollection.GetEnumerator();
	}
}
