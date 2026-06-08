using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders;

internal class AspNetResponseHeaders : IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
	private readonly HttpResponseBase _response;

	private readonly NameValueCollection _headers;

	public ICollection<string> Keys => _headers.AllKeys;

	public ICollection<string[]> Values => _headers.AllKeys.Select((string key) => _headers.GetValues(key)).ToList();

	public int Count => _headers.Count;

	public bool IsReadOnly => false;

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

	internal AspNetResponseHeaders(HttpResponseBase response)
	{
		_response = response;
		_headers = response.Headers;
	}

	private string[] Get(string key)
	{
		if ("Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
		{
			string contentType = _response.ContentType;
			if (string.IsNullOrEmpty(contentType))
			{
				return null;
			}
			return new string[1] { contentType };
		}
		return _headers.GetValues(key);
	}

	private void Set(string key, string[] values)
	{
		if ("Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase) || "Cache-Control".Equals(key, StringComparison.OrdinalIgnoreCase))
		{
			_headers.Remove(key);
			if (values != null)
			{
				Append(key, values, 0);
			}
		}
		else if (values == null || values.Length == 0)
		{
			_headers.Remove(key);
		}
		else
		{
			_headers.Set(key, values[0]);
			Append(key, values, 1);
		}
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
		Append(key, value, 0);
	}

	private void Append(string key, string[] value, int offset)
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
			_response.AppendHeader(key, value[offset]);
			offset++;
		}
	}

	public bool ContainsKey(string key)
	{
		if ("Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
		{
			return !string.IsNullOrEmpty(_response.ContentType);
		}
		return Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
	}

	public bool Remove(string key)
	{
		if (ContainsKey(key))
		{
			Set(key, null);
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
		_response.ClearHeaders();
		_headers.Clear();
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
		if (!string.IsNullOrEmpty(_response.ContentType))
		{
			yield return new KeyValuePair<string, string[]>("Content-Type", new string[1] { _response.ContentType });
		}
		for (int i = 0; i < _headers.Count; i++)
		{
			string key = _headers.Keys[i];
			if (!"Content-Type".Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				yield return new KeyValuePair<string, string[]>(key, _headers.GetValues(i));
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<KeyValuePair<string, string[]>>)this).GetEnumerator();
	}
}
