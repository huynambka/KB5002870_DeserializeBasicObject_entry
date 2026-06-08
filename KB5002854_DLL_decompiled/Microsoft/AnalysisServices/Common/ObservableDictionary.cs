using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Common;

public class ObservableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private Dictionary<TKey, TValue> dictionary;

	public ICollection<TKey> Keys => dictionary.Keys;

	public ICollection<TValue> Values => dictionary.Values;

	public TValue this[TKey key]
	{
		get
		{
			return dictionary[key];
		}
		set
		{
			dictionary[key] = value;
			OnDictionaryChanged();
		}
	}

	public int Count => dictionary.Count;

	public bool IsReadOnly => false;

	public event EventHandler DictionaryChanged;

	public ObservableDictionary()
	{
		dictionary = new Dictionary<TKey, TValue>();
	}

	public ObservableDictionary(IDictionary<TKey, TValue> source)
	{
		dictionary = new Dictionary<TKey, TValue>(source);
	}

	public void Add(TKey key, TValue value)
	{
		dictionary.Add(key, value);
		OnDictionaryChanged();
	}

	public bool ContainsKey(TKey key)
	{
		return dictionary.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		bool flag = dictionary.Remove(key);
		if (flag)
		{
			OnDictionaryChanged();
		}
		return flag;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return dictionary.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Add(item);
		OnDictionaryChanged();
	}

	public void Clear()
	{
		dictionary.Clear();
		OnDictionaryChanged();
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return dictionary.Contains(item);
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)dictionary).CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		bool flag = ((ICollection<KeyValuePair<TKey, TValue>>)dictionary).Remove(item);
		if (flag)
		{
			OnDictionaryChanged();
		}
		return flag;
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)dictionary).GetEnumerator();
	}

	protected void OnDictionaryChanged()
	{
		if (this.DictionaryChanged != null)
		{
			this.DictionaryChanged(this, EventArgs.Empty);
		}
	}
}
