using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("E2A71693-5E01-4ed7-A763-9F53131D603F")]
public sealed class AggregationDimensionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationDimension);

	public AggregationDimension this[string cubeDimensionId] => (AggregationDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public AggregationDimension this[int index] => (AggregationDimension)(object)((ModelComponentCollection)this)[index];

	internal AggregationDimensionCollection(Aggregation parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationDimension Find(string cubeDimensionId)
	{
		return (AggregationDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(AggregationDimension item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationDimension Add(string cubeDimensionId)
	{
		AggregationDimension aggregationDimension = new AggregationDimension(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationDimension);
		return aggregationDimension;
	}

	public void Insert(int index, AggregationDimension item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationDimension Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationDimension aggregationDimension = new AggregationDimension(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationDimension);
		return aggregationDimension;
	}

	public void Remove(AggregationDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationDimension item, bool cleanUp)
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

	public AggregationDimension Move(int fromIndex, int toIndex)
	{
		return (AggregationDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationDimension Move(string cubeDimensionId, int toIndex)
	{
		return (AggregationDimension)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(AggregationDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(AggregationDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
