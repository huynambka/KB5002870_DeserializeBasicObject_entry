using System;
using System.Collections.Generic;

namespace Cobalt;

public class ChangeNotifyValue<TItem> where TItem : class
{
	private TItem _item;

	private readonly Action<TItem> _onBeforeAdd;

	private readonly Action<TItem> _onAfterAdd;

	private readonly Action<TItem> _onBeforeRemove;

	private readonly Action<TItem> _onAfterRemove;

	private static readonly Action<TItem> NullAction = delegate
	{
	};

	public TItem Value
	{
		get
		{
			return _item;
		}
		set
		{
			if (!EqualityComparer<TItem>.Default.Equals(_item, value))
			{
				if (_item != null)
				{
					_onBeforeRemove(_item);
					TItem item = _item;
					_item = null;
					_onAfterRemove(item);
				}
				if (value != null)
				{
					_onBeforeAdd(value);
				}
				_item = value;
				if (_item != null)
				{
					_onAfterAdd(_item);
				}
			}
		}
	}

	public ChangeNotifyValue(Action<TItem> onBeforeAdd, Action<TItem> onAfterAdd, Action<TItem> onBeforeRemove, Action<TItem> onAfterRemove)
	{
		_onBeforeAdd = onBeforeAdd ?? NullAction;
		_onAfterAdd = onAfterAdd ?? NullAction;
		_onBeforeRemove = onBeforeRemove ?? NullAction;
		_onAfterRemove = onAfterRemove ?? NullAction;
	}
}
