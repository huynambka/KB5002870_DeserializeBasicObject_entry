using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class LocalizedNameDictionary : MarshalByRefObject, ILocalizedNameDictionary, IReadOnlyDictionary<int, string>, IReadOnlyCollection<KeyValuePair<int, string>>, IEnumerable<KeyValuePair<int, string>>, IEnumerable
{
	private HybridDictionary dictionary;

	public ICollection<int> Keys
	{
		get
		{
			if (dictionary == null)
			{
				return new int[0];
			}
			int[] array = new int[dictionary.Count];
			int num = 0;
			foreach (DictionaryEntry item in dictionary)
			{
				array[num++] = (int)item.Key;
			}
			return array;
		}
	}

	public ICollection<string> Values
	{
		get
		{
			if (dictionary == null)
			{
				return new string[0];
			}
			string[] array = new string[dictionary.Count];
			int num = 0;
			foreach (DictionaryEntry item in dictionary)
			{
				array[num++] = (string)item.Value;
			}
			return array;
		}
	}

	public string this[int key]
	{
		get
		{
			if (dictionary == null)
			{
				return null;
			}
			return (string)dictionary[key];
		}
	}

	public int Count
	{
		get
		{
			if (dictionary == null)
			{
				return 0;
			}
			return dictionary.Count;
		}
	}

	KeyValuePair<int, string> IReadOnlyCollection<KeyValuePair<int, string>>.this[int index]
	{
		get
		{
			if (dictionary == null)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			foreach (DictionaryEntry item in dictionary)
			{
				if (index == 0)
				{
					return new KeyValuePair<int, string>((int)item.Key, (string)item.Value);
				}
				index--;
			}
			throw new ArgumentOutOfRangeException("index");
		}
	}

	internal void Set(int lcid, string value)
	{
		if (dictionary == null)
		{
			dictionary = new HybridDictionary(1);
		}
		dictionary[lcid] = value;
	}

	public bool ContainsKey(int key)
	{
		if (dictionary == null)
		{
			return false;
		}
		return dictionary.Contains(key);
	}

	public bool TryGetValue(int key, out string value)
	{
		if (dictionary == null)
		{
			value = null;
			return false;
		}
		if (dictionary.Contains(key))
		{
			value = (string)dictionary[key];
			return true;
		}
		value = null;
		return false;
	}

	public bool Contains(KeyValuePair<int, string> item)
	{
		if (dictionary == null)
		{
			return false;
		}
		if (string.Compare(item.Value, (string)dictionary[item.Key], StringComparison.Ordinal) == 0)
		{
			return true;
		}
		return false;
	}

	public void CopyTo(KeyValuePair<int, string>[] array, int arrayIndex)
	{
		if (dictionary == null)
		{
			return;
		}
		foreach (DictionaryEntry item in dictionary)
		{
			ref KeyValuePair<int, string> reference = ref array[arrayIndex++];
			reference = new KeyValuePair<int, string>((int)item.Key, (string)item.Value);
		}
	}

	public IEnumerator<KeyValuePair<int, string>> GetEnumerator()
	{
		if (dictionary == null)
		{
			dictionary = new HybridDictionary(2);
		}
		return new LocalizedNameEnumerator(dictionary.GetEnumerator());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		if (dictionary == null)
		{
			dictionary = new HybridDictionary(2);
		}
		return dictionary.GetEnumerator();
	}
}
