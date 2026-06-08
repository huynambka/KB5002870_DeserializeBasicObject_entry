using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.GridStructs;

public sealed class XmlGridRowCollection : List<XmlGridRow>
{
	private Dictionary<string, XmlGridRow> _keys;

	public XmlGridRow this[string key]
	{
		get
		{
			if (!_keys.ContainsKey(key))
			{
				return null;
			}
			return _keys[key];
		}
		set
		{
			if (_keys.ContainsKey(key))
			{
				_keys[key] = value;
			}
			else
			{
				_keys.Add(key, value);
			}
		}
	}

	public XmlGridRowCollection()
	{
		_keys = new Dictionary<string, XmlGridRow>();
	}

	public XmlGridRow Add(string key, XmlGridRow value)
	{
		Add(value);
		_keys.Add(key, value);
		return value;
	}

	public XmlGridRow Add(string key, string auxKey, XmlGridRow value)
	{
		Add(value);
		_keys.Add(key + auxKey, value);
		return value;
	}

	public void Remove(string key)
	{
		Remove(_keys[key]);
		_keys.Remove(key);
	}

	public new void Clear()
	{
		base.Clear();
		_keys.Clear();
	}

	public void Sort(XmlGridSortColumn[] sortcols, XmlGridGroupColumn[] groupcols)
	{
		Sort(new XmlGridRowComparer(groupcols, sortcols));
	}

	public void Filter(Filter filter)
	{
		if (filter == null)
		{
			throw new ArgumentNullException();
		}
		for (int num = base.Count - 1; num >= 0; num--)
		{
			if (!filter.Eval(base[num]))
			{
				RemoveAt(num);
			}
		}
	}
}
