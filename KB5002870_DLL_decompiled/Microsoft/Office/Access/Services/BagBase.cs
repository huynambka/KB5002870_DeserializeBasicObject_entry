using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal abstract class BagBase<TKey, TValue> : IBag<TKey, TValue>, IEnumerable<KeyValuePair<TKey, ICollection<TValue>>>, IEnumerable
{
	private IDictionary<TKey, ICollection<TValue>> m_dictionary;

	public ICollection<TKey> Keys => m_dictionary.Keys;

	public IEnumerable<TValue> Values
	{
		get
		{
			foreach (KeyValuePair<TKey, ICollection<TValue>> listPair in m_dictionary)
			{
				KeyValuePair<TKey, ICollection<TValue>> keyValuePair = listPair;
				foreach (TValue item in keyValuePair.Value)
				{
					yield return item;
				}
			}
		}
	}

	public ICollection<TValue> this[TKey key]
	{
		get
		{
			ICollection<TValue> collection = m_dictionary[key];
			if (collection.Count == 0)
			{
				throw new KeyNotFoundException();
			}
			return collection;
		}
	}

	protected BagBase(IDictionary<TKey, ICollection<TValue>> dictionary)
	{
		m_dictionary = dictionary;
	}

	public void Add(TKey key, TValue value)
	{
		ICollection<TValue> collection = EnsureCollectionForKey(key);
		if (collection.Contains(value))
		{
			throw new ArgumentException("Value already added to bag.");
		}
		collection.Add(value);
	}

	public bool ContainsKey(TKey key)
	{
		if (m_dictionary.TryGetValue(key, out var value) && value.Count > 0)
		{
			return true;
		}
		return false;
	}

	public bool Remove(TKey key, TValue value)
	{
		if (m_dictionary.TryGetValue(key, out var value2) && value2.Remove(value))
		{
			if (value2.Count == 0)
			{
				m_dictionary.Remove(key);
			}
			return true;
		}
		return false;
	}

	public bool RemoveKey(TKey key)
	{
		return m_dictionary.Remove(key);
	}

	public bool TryGetValue(TKey key, out ICollection<TValue> value)
	{
		if (m_dictionary.TryGetValue(key, out var value2) && value2.Count > 0)
		{
			value = value2;
			return true;
		}
		value = null;
		return false;
	}

	public IEnumerator<KeyValuePair<TKey, ICollection<TValue>>> GetEnumerator()
	{
		return m_dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	protected abstract ICollection<TValue> CreateValueContainer();

	private ICollection<TValue> EnsureCollectionForKey(TKey key)
	{
		if (!m_dictionary.TryGetValue(key, out var value))
		{
			value = CreateValueContainer();
			m_dictionary.Add(key, value);
		}
		return value;
	}
}
