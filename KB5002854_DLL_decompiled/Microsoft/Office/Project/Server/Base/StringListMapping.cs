using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.Office.Project.Server.Base;

internal class StringListMapping : NameObjectCollectionBase
{
	public StringCollection this[int index] => (StringCollection)BaseGet(index);

	public StringCollection this[string key]
	{
		get
		{
			return (StringCollection)BaseGet(key);
		}
		set
		{
			BaseSet(key, value);
		}
	}

	public string[] AllKeys => BaseGetAllKeys();

	public Array AllValues => BaseGetAllValues();

	public bool HasKeys => BaseHasKeys();

	public StringListMapping()
	{
	}

	public StringListMapping(IDictionary d, bool bReadOnly)
	{
		foreach (DictionaryEntry item in d)
		{
			BaseAdd((string)item.Key, item.Value);
		}
		base.IsReadOnly = bReadOnly;
	}

	public void Add(string key, string value)
	{
		StringCollection stringCollection = (StringCollection)BaseGet(key);
		if (stringCollection == null)
		{
			stringCollection = new StringCollection();
			BaseAdd(key, stringCollection);
			stringCollection.Add(value);
		}
		else if (!stringCollection.Contains(value))
		{
			stringCollection.Add(value);
		}
	}

	public void Add(string key, string[] value)
	{
		StringCollection stringCollection = (StringCollection)BaseGet(key);
		if (stringCollection == null)
		{
			stringCollection = new StringCollection();
			BaseAdd(key, stringCollection);
		}
		stringCollection.AddRange(value);
	}

	public void Remove(string key)
	{
		BaseRemove(key);
	}

	public void Remove(int index)
	{
		BaseRemoveAt(index);
	}

	public void Clear()
	{
		BaseClear();
	}
}
