using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPDictionary<T, K> : IDictionary<T, K>, ICollection<KeyValuePair<T, K>>, IEnumerable<KeyValuePair<T, K>>, IDictionary, ICollection, IEnumerable
{
	private IDictionary<T, K> m_dict;

	public ICollection<T> Keys => m_dict.Keys;

	public ICollection<K> Values => m_dict.Values;

	public K this[T key]
	{
		get
		{
			return m_dict[key];
		}
		set
		{
			Validate(key, value);
			m_dict[key] = value;
		}
	}

	public int Count => m_dict.Count;

	public bool IsReadOnly => m_dict.IsReadOnly;

	public bool IsFixedSize => (m_dict as IDictionary).IsFixedSize;

	ICollection IDictionary.Keys => (m_dict as IDictionary).Keys;

	ICollection IDictionary.Values => (m_dict as IDictionary).Values;

	public object this[object key]
	{
		get
		{
			return (m_dict as IDictionary)[key];
		}
		set
		{
			Validate((T)key, (K)value);
			(m_dict as IDictionary)[key] = value;
		}
	}

	public bool IsSynchronized => (m_dict as IDictionary).IsSynchronized;

	public object SyncRoot => (m_dict as IDictionary).SyncRoot;

	public SPDictionary(IEqualityComparer<T> comp)
	{
		m_dict = new Dictionary<T, K>(comp);
	}

	public virtual void Validate(T changedKey, K changedVal)
	{
	}

	public void Add(T key, K value)
	{
		Validate(key, value);
		m_dict.Add(key, value);
	}

	public bool ContainsKey(T key)
	{
		return m_dict.ContainsKey(key);
	}

	public bool Remove(T key)
	{
		if (m_dict.ContainsKey(key))
		{
			Validate(key, m_dict[key]);
		}
		return m_dict.Remove(key);
	}

	public bool TryGetValue(T key, out K value)
	{
		return m_dict.TryGetValue(key, out value);
	}

	public void Add(KeyValuePair<T, K> item)
	{
		Validate(item.Key, item.Value);
		m_dict.Add(item);
	}

	public void Clear()
	{
		m_dict.Clear();
	}

	public bool Contains(KeyValuePair<T, K> item)
	{
		return m_dict.Contains(item);
	}

	public void CopyTo(KeyValuePair<T, K>[] array, int arrayIndex)
	{
		m_dict.CopyTo(array, arrayIndex);
	}

	public bool Remove(KeyValuePair<T, K> item)
	{
		Validate(item.Key, item.Value);
		return m_dict.Remove(item);
	}

	public IEnumerator<KeyValuePair<T, K>> GetEnumerator()
	{
		return m_dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_dict.GetEnumerator();
	}

	public void Add(object key, object value)
	{
		Validate((T)key, (K)value);
		(m_dict as IDictionary).Add(key, value);
	}

	public bool Contains(object key)
	{
		return (m_dict as IDictionary).Contains(key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return (m_dict as IDictionary).GetEnumerator();
	}

	public void Remove(object key)
	{
		if (m_dict.ContainsKey((T)key))
		{
			Validate((T)key, m_dict[(T)key]);
		}
		(m_dict as IDictionary).Remove(key);
	}

	public void CopyTo(Array array, int index)
	{
		(m_dict as IDictionary).CopyTo(array, index);
	}
}
