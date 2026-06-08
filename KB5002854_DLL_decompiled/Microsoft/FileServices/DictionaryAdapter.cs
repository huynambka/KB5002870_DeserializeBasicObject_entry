using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.FileServices;

internal class DictionaryAdapter<TKey, TInputValue, TOutputValue> : IDictionary<TKey, TOutputValue>, ICollection<KeyValuePair<TKey, TOutputValue>>, IEnumerable<KeyValuePair<TKey, TOutputValue>>, IEnumerable where TInputValue : TOutputValue
{
	private readonly IDictionary<TKey, TInputValue> m_innerDictionary;

	public TOutputValue this[TKey key]
	{
		get
		{
			return (TOutputValue)(object)m_innerDictionary[key];
		}
		set
		{
			m_innerDictionary[key] = (TInputValue)(object)value;
		}
	}

	public int Count => m_innerDictionary.Count;

	public bool IsReadOnly => m_innerDictionary.IsReadOnly;

	public ICollection<TKey> Keys => m_innerDictionary.Keys;

	public ICollection<TOutputValue> Values => m_innerDictionary.Values.Select((TInputValue x) => (TOutputValue)(object)x).ToList();

	public DictionaryAdapter(IDictionary<TKey, TInputValue> innerDictionary)
	{
		if (innerDictionary == null)
		{
			throw new ArgumentNullException("innerDictionary");
		}
		m_innerDictionary = innerDictionary;
	}

	public void Add(KeyValuePair<TKey, TOutputValue> item)
	{
		m_innerDictionary.Add(item.Key, (TInputValue)(object)item.Value);
	}

	public void Add(TKey key, TOutputValue value)
	{
		m_innerDictionary.Add(key, (TInputValue)(object)value);
	}

	public void Clear()
	{
		m_innerDictionary.Clear();
	}

	public bool Contains(KeyValuePair<TKey, TOutputValue> item)
	{
		throw new NotImplementedException();
	}

	public bool ContainsKey(TKey key)
	{
		return m_innerDictionary.ContainsKey(key);
	}

	public void CopyTo(KeyValuePair<TKey, TOutputValue>[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public IEnumerator<KeyValuePair<TKey, TOutputValue>> GetEnumerator()
	{
		return m_innerDictionary.Select((KeyValuePair<TKey, TInputValue> x) => new KeyValuePair<TKey, TOutputValue>(x.Key, (TOutputValue)(object)x.Value)).GetEnumerator();
	}

	public bool Remove(KeyValuePair<TKey, TOutputValue> item)
	{
		return m_innerDictionary.Remove(new KeyValuePair<TKey, TInputValue>(item.Key, (TInputValue)(object)item.Value));
	}

	public bool Remove(TKey key)
	{
		return m_innerDictionary.Remove(key);
	}

	public bool TryGetValue(TKey key, out TOutputValue value)
	{
		TInputValue value2;
		bool result = m_innerDictionary.TryGetValue(key, out value2);
		value = (TOutputValue)(object)value2;
		return result;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
