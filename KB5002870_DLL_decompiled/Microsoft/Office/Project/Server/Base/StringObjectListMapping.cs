using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.Office.Project.Server.Base;

internal class StringObjectListMapping : NameObjectCollectionBase
{
	public ArrayList this[int index] => (ArrayList)BaseGet(index);

	public ArrayList this[string key]
	{
		get
		{
			return (ArrayList)BaseGet(key);
		}
		set
		{
			BaseSet(key, value);
		}
	}

	public string[] AllKeys => BaseGetAllKeys();

	public Array AllValues => BaseGetAllValues();

	public bool HasKeys => BaseHasKeys();

	public StringObjectListMapping()
	{
	}

	public StringObjectListMapping(IDictionary d, bool bReadOnly)
	{
		foreach (DictionaryEntry item in d)
		{
			BaseAdd((string)item.Key, item.Value);
		}
		base.IsReadOnly = bReadOnly;
	}

	public void Add(string key, object value)
	{
		ArrayList arrayList = (ArrayList)BaseGet(key);
		if (arrayList == null)
		{
			arrayList = new ArrayList();
			BaseAdd(key, arrayList);
			arrayList.Add(value);
		}
		else if (!arrayList.Contains(value))
		{
			arrayList.Add(value);
		}
	}

	public void Add(string key, string[] value)
	{
		ArrayList arrayList = (ArrayList)BaseGet(key);
		if (arrayList == null)
		{
			arrayList = new ArrayList();
			BaseAdd(key, arrayList);
		}
		arrayList.AddRange(value);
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
