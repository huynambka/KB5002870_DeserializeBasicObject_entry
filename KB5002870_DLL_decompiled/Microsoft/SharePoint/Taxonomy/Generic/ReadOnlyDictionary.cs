using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Generic;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReadOnlyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IDictionary, ICollection, IEnumerable
{
	private IDictionary<TKey, TValue> dictionary;

	public ICollection<TKey> Keys
	{
		get
		{
			ICollection<TKey> keys = dictionary.Keys;
			if (!keys.IsReadOnly)
			{
				return new ReadOnlyCollection<TKey>(keys.ToList());
			}
			return keys;
		}
	}

	public ICollection<TValue> Values
	{
		get
		{
			ICollection<TValue> values = dictionary.Values;
			if (!values.IsReadOnly)
			{
				return new ReadOnlyCollection<TValue>(values.ToList());
			}
			return values;
		}
	}

	public TValue this[TKey key] => dictionary[key];

	public int Count => dictionary.Count;

	public bool IsReadOnly => true;

	TValue IDictionary<TKey, TValue>.this[TKey key]
	{
		get
		{
			return this[key];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool IDictionary.IsFixedSize => false;

	bool IDictionary.IsReadOnly => true;

	ICollection IDictionary.Keys
	{
		get
		{
			if (this.dictionary is IDictionary dictionary)
			{
				return dictionary.Keys;
			}
			return this.dictionary.Keys.ToArray();
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			if (this.dictionary is IDictionary dictionary)
			{
				return dictionary.Values;
			}
			return this.dictionary.Values.ToArray();
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			if (this.dictionary is IDictionary dictionary)
			{
				return dictionary[key];
			}
			return this.dictionary[(TKey)key];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal ReadOnlyDictionary(IDictionary<TKey, TValue> dictionary)
	{
		CommonUtilities.ConfirmNotNull(dictionary, "dictionary");
		this.dictionary = dictionary;
	}

	public bool ContainsKey(TKey key)
	{
		return dictionary.ContainsKey(key);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return dictionary.TryGetValue(key, out value);
	}

	void IDictionary<TKey, TValue>.Add(TKey key, TValue value)
	{
		throw new NotSupportedException();
	}

	bool IDictionary<TKey, TValue>.Remove(TKey key)
	{
		throw new NotSupportedException();
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Clear()
	{
		throw new NotSupportedException();
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		return dictionary.Contains(item);
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		dictionary.CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		throw new NotSupportedException();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return dictionary.GetEnumerator();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)dictionary).GetEnumerator();
	}

	void IDictionary.Add(object key, object value)
	{
		throw new NotSupportedException();
	}

	void IDictionary.Clear()
	{
		throw new NotSupportedException();
	}

	bool IDictionary.Contains(object key)
	{
		if (this.dictionary is IDictionary dictionary)
		{
			return dictionary.Contains(key);
		}
		return this.dictionary.ContainsKey((TKey)key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		IDictionary dictionary = this.dictionary as IDictionary;
		if (dictionary == null)
		{
			dictionary = new Dictionary<TKey, TValue>(this.dictionary);
		}
		return dictionary.GetEnumerator();
	}

	void IDictionary.Remove(object key)
	{
		throw new NotImplementedException();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		IDictionary dictionary = this.dictionary as IDictionary;
		if (dictionary == null)
		{
			dictionary = new Dictionary<TKey, TValue>(this.dictionary);
		}
		dictionary.CopyTo(array, index);
	}
}
