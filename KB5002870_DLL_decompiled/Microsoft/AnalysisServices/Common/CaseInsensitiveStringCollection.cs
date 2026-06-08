using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Common;

public sealed class CaseInsensitiveStringCollection : ICollection<string>, IEnumerable<string>, IEnumerable
{
	private List<string> list = new List<string>();

	public int Count => list.Count;

	public bool IsReadOnly => false;

	public void Add(string item)
	{
		if (!Contains(item))
		{
			list.Add(item);
		}
	}

	public void AddIgnoreDuplicates(string item)
	{
		if (!Contains(item))
		{
			list.Add(item);
		}
	}

	public void Clear()
	{
		list.Clear();
	}

	public bool Contains(string item)
	{
		return IndexOf(item) != -1;
	}

	public void CopyTo(string[] array, int arrayIndex)
	{
		list.CopyTo(array, arrayIndex);
	}

	public bool Remove(string item)
	{
		int num = IndexOf(item);
		if (num == -1)
		{
			return false;
		}
		list.RemoveAt(num);
		return true;
	}

	private int IndexOf(string item)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (string.Compare(list[i], item, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public IEnumerator<string> GetEnumerator()
	{
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return list.GetEnumerator();
	}
}
