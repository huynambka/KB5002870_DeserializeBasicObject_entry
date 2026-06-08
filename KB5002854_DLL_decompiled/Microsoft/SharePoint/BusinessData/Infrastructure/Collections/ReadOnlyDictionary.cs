using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ReadOnlyDictionary<TKey, TValue> : MarshalByRefObject, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private Dictionary<TKey, TValue> dictionary;

	public ICollection<TKey> Keys => dictionary.Keys;

	public ICollection<TValue> Values => dictionary.Values;

	public virtual TValue this[TKey key] => dictionary[key];

	public int Count => dictionary.Count;

	public virtual KeyValuePair<TKey, TValue> this[int index]
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<TKey, TValue> item in dictionary)
			{
				if (index == num)
				{
					return item;
				}
				num++;
			}
			throw new IndexOutOfRangeException();
		}
	}

	public ReadOnlyDictionary()
	{
		dictionary = new Dictionary<TKey, TValue>(5);
	}

	public ReadOnlyDictionary(int size)
	{
		dictionary = new Dictionary<TKey, TValue>(size);
	}

	internal virtual void Set(TKey key, TValue item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		dictionary[key] = item;
	}

	internal void Clear()
	{
		dictionary.Clear();
	}

	internal void Remove(TKey key)
	{
		dictionary.Remove(key);
	}

	public bool ContainsKey(TKey key)
	{
		return dictionary.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return dictionary.TryGetValue(key, out value);
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		foreach (KeyValuePair<TKey, TValue> item2 in dictionary)
		{
			if (item2.Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		int num = 0;
		foreach (KeyValuePair<TKey, TValue> item in dictionary)
		{
			if (num >= arrayIndex)
			{
				array[num] = item;
			}
			num++;
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return dictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)dictionary).GetEnumerator();
	}
}
