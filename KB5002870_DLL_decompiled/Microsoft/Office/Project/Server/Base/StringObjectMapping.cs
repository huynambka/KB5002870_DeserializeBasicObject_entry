using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.Office.Project.Server.Base;

internal class StringObjectMapping : NameObjectCollectionBase
{
	public object this[int index] => BaseGet(index);

	public object this[string key]
	{
		get
		{
			return BaseGet(key);
		}
		set
		{
			BaseSet(key, value);
		}
	}

	public string[] AllKeys => BaseGetAllKeys();

	public Array AllValues => BaseGetAllValues();

	public string[] AllStringValues => (string[])BaseGetAllValues(Type.GetType("System.String"));

	public bool HasKeys => BaseHasKeys();

	public StringObjectMapping()
	{
	}

	public StringObjectMapping(IDictionary d, bool bReadOnly)
	{
		foreach (DictionaryEntry item in d)
		{
			BaseAdd((string)item.Key, item.Value);
		}
		base.IsReadOnly = bReadOnly;
	}

	public void Add(string key, object value)
	{
		BaseAdd(key, value);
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

	public bool ContainsKey(string key)
	{
		return this[key] != null;
	}
}
