using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("23557E9B-3849-4f82-AED9-45B26424E6A0")]
public sealed class AggregationDesignDimensionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationDesignDimension);

	public AggregationDesignDimension this[string cubeDimensionId] => (AggregationDesignDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public AggregationDesignDimension this[int index] => (AggregationDesignDimension)(object)((ModelComponentCollection)this)[index];

	internal AggregationDesignDimensionCollection(AggregationDesign parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationDesignDimension Find(string cubeDimensionId)
	{
		return (AggregationDesignDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(AggregationDesignDimension item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationDesignDimension Add(string cubeDimensionId)
	{
		AggregationDesignDimension aggregationDesignDimension = new AggregationDesignDimension(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationDesignDimension);
		return aggregationDesignDimension;
	}

	public void Insert(int index, AggregationDesignDimension item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationDesignDimension Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationDesignDimension aggregationDesignDimension = new AggregationDesignDimension(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationDesignDimension);
		return aggregationDesignDimension;
	}

	public void Remove(AggregationDesignDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationDesignDimension item, bool cleanUp)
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

	public AggregationDesignDimension Move(int fromIndex, int toIndex)
	{
		return (AggregationDesignDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationDesignDimension Move(string cubeDimensionId, int toIndex)
	{
		return (AggregationDesignDimension)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(AggregationDesignDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationDesignDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(AggregationDesignDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
