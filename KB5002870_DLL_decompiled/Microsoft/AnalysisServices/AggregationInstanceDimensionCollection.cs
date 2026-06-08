using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BB67D036-645E-4366-BCD2-2A3F2A97A63B")]
public sealed class AggregationInstanceDimensionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationInstanceDimension);

	public AggregationInstanceDimension this[string cubeDimensionId] => (AggregationInstanceDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public AggregationInstanceDimension this[int index] => (AggregationInstanceDimension)(object)((ModelComponentCollection)this)[index];

	internal AggregationInstanceDimensionCollection(AggregationInstance parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationInstanceDimension Find(string cubeDimensionId)
	{
		return (AggregationInstanceDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(AggregationInstanceDimension item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationInstanceDimension Add(string cubeDimensionId)
	{
		AggregationInstanceDimension aggregationInstanceDimension = new AggregationInstanceDimension(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationInstanceDimension);
		return aggregationInstanceDimension;
	}

	public void Insert(int index, AggregationInstanceDimension item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationInstanceDimension Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationInstanceDimension aggregationInstanceDimension = new AggregationInstanceDimension(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationInstanceDimension);
		return aggregationInstanceDimension;
	}

	public void Remove(AggregationInstanceDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationInstanceDimension item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string cubeDimensionId)
	{
		((ModelComponentCollection)this).Remove(cubeDimensionId, true);
	}

	public void Remove(string cubeDimensionId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(cubeDimensionId, cleanUp);
	}

	public AggregationInstanceDimension Move(int fromIndex, int toIndex)
	{
		return (AggregationInstanceDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationInstanceDimension Move(string cubeDimensionId, int toIndex)
	{
		return (AggregationInstanceDimension)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(AggregationInstanceDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationInstanceDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(AggregationInstanceDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
