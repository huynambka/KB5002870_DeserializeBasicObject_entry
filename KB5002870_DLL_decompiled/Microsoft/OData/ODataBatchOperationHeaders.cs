using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.OData;

internal sealed class ODataBatchOperationHeaders : IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	private readonly Dictionary<string, string> caseSensitiveDictionary;

	public string this[string key]
	{
		get
		{
			if (TryGetValue(key, out var value))
			{
				return value;
			}
			throw new KeyNotFoundException(Strings.ODataBatchOperationHeaderDictionary_KeyNotFound(key));
		}
		set
		{
			caseSensitiveDictionary[key] = value;
		}
	}

	public ODataBatchOperationHeaders()
	{
		caseSensitiveDictionary = new Dictionary<string, string>(StringComparer.Ordinal);
	}

	public void Add(string key, string value)
	{
		caseSensitiveDictionary.Add(key, value);
	}

	public bool ContainsKeyOrdinal(string key)
	{
		return caseSensitiveDictionary.ContainsKey(key);
	}

	public bool Remove(string key)
	{
		if (caseSensitiveDictionary.Remove(key))
		{
			return true;
		}
		key = FindKeyIgnoreCase(key);
		if (key == null)
		{
			return false;
		}
		return caseSensitiveDictionary.Remove(key);
	}

	public bool TryGetValue(string key, out string value)
	{
		if (caseSensitiveDictionary.TryGetValue(key, out value))
		{
			return true;
		}
		key = FindKeyIgnoreCase(key);
		if (key == null)
		{
			value = null;
			return false;
		}
		return caseSensitiveDictionary.TryGetValue(key, out value);
	}

	public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
	{
		return caseSensitiveDictionary.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return caseSensitiveDictionary.GetEnumerator();
	}

	private string FindKeyIgnoreCase(string key)
	{
		string text = null;
		foreach (string key2 in caseSensitiveDictionary.Keys)
		{
			if (string.Compare(key2, key, StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (text != null)
				{
					throw new ODataException(Strings.ODataBatchOperationHeaderDictionary_DuplicateCaseInsensitiveKeys(key));
				}
				text = key2;
			}
		}
		return text;
	}
}
