using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class ChangeNotifyList<TItem> : ListBase<TItem>
{
	private List<TItem> _list;

	private readonly Action<TItem> _onBeforeAdd;

	private readonly Action<TItem> _onAfterAdd;

	private readonly Action<TItem> _onBeforeRemove;

	private readonly Action<TItem> _onAfterRemove;

	private static readonly Action<TItem> NullAction = delegate
	{
	};

	public override int Count => _list.Count;

	public override bool IsReadOnly => false;

	public override TItem this[int index]
	{
		get
		{
			return _list[index];
		}
		set
		{
			TItem obj = _list[index];
			_onBeforeRemove(obj);
			_onBeforeAdd(value);
			_list[index] = value;
			_onAfterAdd(value);
			_onAfterRemove(obj);
		}
	}

	public ChangeNotifyList(Action<TItem> onBeforeAdd, Action<TItem> onAfterAdd, Action<TItem> onBeforeRemove, Action<TItem> onAfterRemove)
	{
		_list = new List<TItem>();
		_onBeforeAdd = onBeforeAdd ?? NullAction;
		_onAfterAdd = onAfterAdd ?? NullAction;
		_onBeforeRemove = onBeforeRemove ?? NullAction;
		_onAfterRemove = onAfterRemove ?? NullAction;
	}

	public override IEnumerator<TItem> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	public override void Add(TItem item)
	{
		_onBeforeAdd(item);
		_list.Add(item);
		_onAfterAdd(item);
	}

	public override void Clear()
	{
		List<TItem> list = _list;
		foreach (TItem item in list)
		{
			_onBeforeRemove(item);
		}
		_list = new List<TItem>();
		foreach (TItem item2 in list)
		{
			_onAfterRemove(item2);
		}
	}

	public override bool Contains(TItem item)
	{
		return _list.Contains(item);
	}

	public override void CopyTo(TItem[] array, int arrayIndex)
	{
		_list.CopyTo(array, arrayIndex);
	}

	public override bool Remove(TItem item)
	{
		if (_list.Contains(item))
		{
			_onBeforeRemove(item);
			_list.Remove(item);
			_onAfterRemove(item);
			return true;
		}
		return false;
	}

	public override int IndexOf(TItem item)
	{
		return _list.IndexOf(item);
	}

	public override void Insert(int index, TItem item)
	{
		_onBeforeAdd(item);
		_list.Insert(index, item);
		_onAfterAdd(item);
	}

	public override void RemoveAt(int index)
	{
		TItem obj = _list[index];
		_onBeforeRemove(obj);
		_list.RemoveAt(index);
		_onAfterRemove(obj);
	}
}
