using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Common;

public sealed class CustomOrderedDictionary
{
	private Dictionary<string, string> objectTable;

	private List<string> objectArray;

	private Dictionary<string, int> indexTable;

	public string this[int index] => objectTable[objectArray[index]];

	public string this[string key]
	{
		get
		{
			return objectTable[key];
		}
		set
		{
			int index = IndexOfKey(key);
			if (objectTable.ContainsKey(key))
			{
				objectTable[key] = value;
				objectArray[index] = key;
			}
			else
			{
				Add(key, value);
			}
		}
	}

	public int Count => objectArray.Count;

	public string[] Keys => objectArray.ToArray();

	public CustomOrderedDictionary()
	{
		objectArray = new List<string>();
		objectTable = new Dictionary<string, string>();
		indexTable = new Dictionary<string, int>();
	}

	public void Insert(int index, string key, string value)
	{
		if (index <= Count && index >= 0)
		{
			objectTable.Add(key, value);
			objectArray.Insert(index, key);
			RefreshIndexTable();
		}
	}

	public void RemoveAt(int index)
	{
		if (index <= Count && index >= 0)
		{
			objectTable.Remove(objectArray[index]);
			objectArray.RemoveAt(index);
			RefreshIndexTable();
		}
	}

	public void Remove(string key)
	{
		objectArray.RemoveAt(IndexOfKey(key));
		objectTable.Remove(key);
		RefreshIndexTable();
	}

	public int IndexOfKey(string key)
	{
		int value = -1;
		indexTable.TryGetValue(key, out value);
		return value;
	}

	public string GetKey(int index)
	{
		return objectArray[index];
	}

	public void Clear()
	{
		objectTable.Clear();
		objectArray.Clear();
		indexTable.Clear();
	}

	public bool Contains(string key)
	{
		return objectTable.ContainsKey(key);
	}

	public void Add(string key, string value)
	{
		objectArray.Add(key);
		objectTable.Add(key, value);
		indexTable.Add(key, Count - 1);
	}

	public void InsertFront(int sourceIndex, int targetIndex)
	{
		if (targetIndex > Count || targetIndex < 0)
		{
			throw new IndexOutOfRangeException();
		}
		if (sourceIndex >= Count || sourceIndex < 0)
		{
			throw new IndexOutOfRangeException();
		}
		if (sourceIndex != targetIndex)
		{
			string key = GetKey(sourceIndex);
			string value = this[sourceIndex];
			if (sourceIndex < targetIndex)
			{
				RemoveAt(sourceIndex);
				Insert(targetIndex - 1, key, value);
			}
			else
			{
				RemoveAt(sourceIndex);
				Insert(targetIndex, key, value);
			}
			RefreshIndexTable();
		}
	}

	private void RefreshIndexTable()
	{
		indexTable.Clear();
		for (int i = 0; i < objectArray.Count; i++)
		{
			indexTable.Add(objectArray[i], i);
		}
	}
}
