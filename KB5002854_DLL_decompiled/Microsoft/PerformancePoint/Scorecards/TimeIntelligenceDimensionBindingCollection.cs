using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceDimensionBindingCollection : KeyedCollection<DateAggregationTypes, TimeIntelligenceDimensionBinding>
{
	[NonSerialized]
	private List<TimeIntelligenceDimensionBinding> _order = new List<TimeIntelligenceDimensionBinding>();

	public List<TimeIntelligenceDimensionBinding> Order
	{
		get
		{
			if (_order == null || _order.Count != base.Count)
			{
				_order = new List<TimeIntelligenceDimensionBinding>(this);
				_order.Sort(TimeIntelligenceDimensionBinding.Compare);
				_order.Reverse();
			}
			return _order;
		}
	}

	public void Add(DateAggregationTypes level, string levelUniqueName, string displayName, string uniqueName)
	{
		Add(new TimeIntelligenceDimensionBinding(level, levelUniqueName, displayName, uniqueName));
	}

	protected override DateAggregationTypes GetKeyForItem(TimeIntelligenceDimensionBinding item)
	{
		return item.Level;
	}

	public TimeIntelligenceDimensionBinding GetAncestor(TimeIntelligenceDimensionBinding item, int offset)
	{
		if (_order == null || _order.Count != base.Count)
		{
			_order = new List<TimeIntelligenceDimensionBinding>(this);
			_order.Sort(TimeIntelligenceDimensionBinding.Compare);
			_order.Reverse();
		}
		int num = _order.IndexOf(item);
		if (num != -1)
		{
			num -= offset;
			if (num >= 0 && num < _order.Count)
			{
				return _order[num];
			}
		}
		return null;
	}

	public TimeIntelligenceDimensionBinding GetAncestor(DateAggregationTypes level, int offset)
	{
		return GetAncestor(base[level], offset);
	}

	public TimeIntelligenceDimensionBinding GetDescendant(TimeIntelligenceDimensionBinding item, int offset)
	{
		if (_order == null || _order.Count != base.Count)
		{
			_order = new List<TimeIntelligenceDimensionBinding>(this);
			_order.Sort(TimeIntelligenceDimensionBinding.Compare);
			_order.Reverse();
		}
		int num = _order.IndexOf(item);
		if (num != -1)
		{
			num += offset;
			if (num >= 0 && num < _order.Count)
			{
				return _order[num];
			}
		}
		return null;
	}

	public TimeIntelligenceDimensionBinding GetDescendant(DateAggregationTypes level, int offset)
	{
		return GetDescendant(base[level], offset);
	}

	protected override void ClearItems()
	{
		base.ClearItems();
		_order = null;
	}

	protected override void InsertItem(int index, TimeIntelligenceDimensionBinding item)
	{
		base.InsertItem(index, item);
		_order = null;
	}

	protected override void RemoveItem(int index)
	{
		base.RemoveItem(index);
		_order = null;
	}

	protected override void SetItem(int index, TimeIntelligenceDimensionBinding item)
	{
		base.SetItem(index, item);
		_order = null;
	}

	public virtual void Validate()
	{
		for (int i = 0; i < base.Count; i++)
		{
			base[i].Validate();
		}
	}
}
