using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceLevelBindingCollection : KeyedCollection<DateAggregationTypes, TimeIntelligenceLevelBinding>
{
	[NonSerialized]
	private List<TimeIntelligenceLevelBinding> _order = new List<TimeIntelligenceLevelBinding>();

	public void Add(DateAggregationTypes level, string uniqueName)
	{
		Add(new TimeIntelligenceLevelBinding(level, uniqueName));
	}

	protected override DateAggregationTypes GetKeyForItem(TimeIntelligenceLevelBinding item)
	{
		return item.Level;
	}

	public TimeIntelligenceLevelBinding GetAncestor(TimeIntelligenceLevelBinding item, int offset)
	{
		if (_order == null || _order.Count != base.Count)
		{
			_order = new List<TimeIntelligenceLevelBinding>(this);
			_order.Sort(TimeIntelligenceLevelBinding.Compare);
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

	public TimeIntelligenceLevelBinding GetDescendant(TimeIntelligenceLevelBinding item, int offset)
	{
		if (_order == null || _order.Count != base.Count)
		{
			_order = new List<TimeIntelligenceLevelBinding>(this);
			_order.Sort(TimeIntelligenceLevelBinding.Compare);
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

	protected override void ClearItems()
	{
		base.ClearItems();
		_order = null;
	}

	protected override void InsertItem(int index, TimeIntelligenceLevelBinding item)
	{
		base.InsertItem(index, item);
		_order = null;
	}

	protected override void RemoveItem(int index)
	{
		base.RemoveItem(index);
		_order = null;
	}

	protected override void SetItem(int index, TimeIntelligenceLevelBinding item)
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
