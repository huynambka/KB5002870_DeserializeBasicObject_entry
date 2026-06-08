using System.Collections;

namespace Microsoft.SharePoint.WebPartPages;

internal class CacheKeyGenerator
{
	private SortedList _list;

	public SortedList List
	{
		get
		{
			if (_list == null)
			{
				_list = new SortedList();
			}
			return _list;
		}
		set
		{
			_list = value;
		}
	}

	public void AddNameValue(string name, string value)
	{
		List.Remove(name);
		List.Add(name, value);
	}

	public void AddNameValueNoOverwrite(string name, string value)
	{
		int num = 0;
		string key = name;
		if (List.Contains(key))
		{
			do
			{
				num++;
				key = name;
				key += num;
			}
			while (List.Contains(key));
		}
		List.Add(key, value);
	}

	public string GetCacheKey()
	{
		string text = "DVWPXML;";
		for (int i = 0; i < List.Count; i++)
		{
			text += List.GetKey(i);
			text += "=";
			text += List.GetByIndex(i);
			if (i + 1 < List.Count)
			{
				text += ";";
			}
		}
		return text;
	}
}
