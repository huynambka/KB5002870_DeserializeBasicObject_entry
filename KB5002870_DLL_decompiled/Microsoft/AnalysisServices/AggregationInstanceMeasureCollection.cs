using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("7A5BED13-C9C9-4049-B78C-2919538B7449")]
public sealed class AggregationInstanceMeasureCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationInstanceMeasure);

	public AggregationInstanceMeasure this[string measureId] => (AggregationInstanceMeasure)(object)((ModelComponentCollection)this).GetItem(measureId, true, "MeasureID");

	public AggregationInstanceMeasure this[int index] => (AggregationInstanceMeasure)(object)((ModelComponentCollection)this)[index];

	internal AggregationInstanceMeasureCollection(AggregationInstance parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationInstanceMeasure Find(string measureId)
	{
		return (AggregationInstanceMeasure)(object)((ModelComponentCollection)this).GetItem(measureId, false, (string)null);
	}

	public int Add(AggregationInstanceMeasure item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationInstanceMeasure Add(string measureId)
	{
		AggregationInstanceMeasure aggregationInstanceMeasure = new AggregationInstanceMeasure(measureId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationInstanceMeasure);
		return aggregationInstanceMeasure;
	}

	public void Insert(int index, AggregationInstanceMeasure item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationInstanceMeasure Insert(int index, string measureId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationInstanceMeasure aggregationInstanceMeasure = new AggregationInstanceMeasure(measureId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationInstanceMeasure);
		return aggregationInstanceMeasure;
	}

	public void Remove(AggregationInstanceMeasure item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationInstanceMeasure item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string measureId)
	{
		((ModelComponentCollection)this).Remove(measureId, true);
	}

	public void Remove(string measureId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(measureId, cleanUp);
	}

	public AggregationInstanceMeasure Move(int fromIndex, int toIndex)
	{
		return (AggregationInstanceMeasure)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationInstanceMeasure Move(string measureId, int toIndex)
	{
		return (AggregationInstanceMeasure)(object)((ModelComponentCollection)this).Move(measureId, toIndex);
	}

	public void Move(AggregationInstanceMeasure item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationInstanceMeasure item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string measureId)
	{
		return ((ModelComponentCollection)this).Contains(measureId);
	}

	public int IndexOf(AggregationInstanceMeasure item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string measureId)
	{
		return ((ModelComponentCollection)this).IndexOf(measureId);
	}
}
