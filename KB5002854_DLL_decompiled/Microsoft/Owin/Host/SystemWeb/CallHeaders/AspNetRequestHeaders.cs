using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders;

internal class AspNetRequestHeaders : IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
	private readonly HttpRequestBase _httpRequest;

	public ICollection<string> Keys => Headers.AllKeys;

	public ICollection<string[]> Values => Headers.AllKeys.Select((string key) => Headers.GetValues(key)).ToList();

	public int Count => Headers.Count;

	public bool IsReadOnly => false;

	private NameValueCollection Headers => _httpRequest.Headers;

	public string[] this[string key]
	{
		get
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string[] array = Get(key);
			if (array == null)
			{
				throw new KeyNotFoundException(key);
			}
			return array;
		}
		set
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			Set(key, value);
		}
	}

	internal AspNetRequestHeaders(HttpRequestBase httpRequest)
	{
		_httpRequest = httpRequest;
	}

	private string[] Get(string key)
	{
		return Headers.GetValues(key);
	}

	private void Set(string key, string[] values)
	{
		if (values == null || values.Length == 0)
		{
			Headers.Remove(key);
			return;
		}
		Headers.Set(key, values[0]);
		Add(key, values, 1);
	}

	public void Add(KeyValuePair<string, string[]> item)
	{
		Add(item.Key, item.Value);
	}

	public void Add(string key, string[] value)
	{
		if (ContainsKey(key))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_DuplicateKey, new object[1] { key }));
		}
		Add(key, value, 0);
	}

	private void Add(string key, string[] value, int offset)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		while (offset < value.Length)
		{
			Headers.Add(key, value[offset]);
			offset++;
		}
	}

	public bool ContainsKey(string key)
	{
		return Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
	}

	public bool Remove(string key)
	{
		if (ContainsKey(key))
		{
			Headers.Remove(key);
			return true;
		}
		return false;
	}

	public bool TryGetValue(string key, out string[] value)
	{
		value = Get(key);
		return value != null;
	}

	public void Clear()
	{
		Headers.Clear();
	}

	public bool Contains(KeyValuePair<string, string[]> item)
	{
		if (TryGetValue(item.Key, out var value))
		{
			return object.ReferenceEquals(item.Value, value);
		}
		return false;
	}

	public void CopyTo(KeyValuePair<string, string[]>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex > Count - array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex", arrayIndex, string.Empty);
		}
		using IEnumerator<KeyValuePair<string, string[]>> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<string, string[]> current = enumerator.Current;
			array[arrayIndex++] = current;
		}
	}

	public bool Remove(KeyValuePair<string, string[]> item)
	{
		if (Contains(item))
		{
			return Remove(item.Key);
		}
		return false;
	}

	public IEnumerator<KeyValuePair<string, string[]>> GetEnumerator()
	{
		for (int i = 0; i < Headers.Count; i++)
		{
			yield return new KeyValuePair<string, string[]>(Headers.Keys[i], Headers.GetValues(i));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, string[]>>)this).GetEnumerator();
	}
}
