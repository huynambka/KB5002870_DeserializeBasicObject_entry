using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Owin.Host.SystemWeb.CallEnvironment;

internal class NilDictionary : IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private static readonly string[] EmptyKeys = new string[0];

	private static readonly object[] EmptyValues = new object[0];

	private static readonly IEnumerable<KeyValuePair<string, object>> EmptyKeyValuePairs = Enumerable.Empty<KeyValuePair<string, object>>();

	public int Count => 0;

	public bool IsReadOnly => false;

	public ICollection<string> Keys => EmptyKeys;

	public ICollection<object> Values => EmptyValues;

	public object this[string key]
	{
		get
		{
			throw new KeyNotFoundException(key);
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return EmptyKeyValuePairs.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return EmptyKeyValuePairs.GetEnumerator();
	}

	public void Add(KeyValuePair<string, object> item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
	}

	public bool Contains(KeyValuePair<string, object> item)
	{
		return false;
	}

	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
	{
	}

	public bool Remove(KeyValuePair<string, object> item)
	{
		return false;
	}

	public bool ContainsKey(string key)
	{
		return false;
	}

	public void Add(string key, object value)
	{
		throw new NotImplementedException();
	}

	public bool Remove(string key)
	{
		return false;
	}

	public bool TryGetValue(string key, out object value)
	{
		value = null;
		return false;
	}
}
