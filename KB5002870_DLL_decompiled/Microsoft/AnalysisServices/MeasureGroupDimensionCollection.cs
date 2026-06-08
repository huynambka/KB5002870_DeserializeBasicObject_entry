using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("E7ECA830-47FE-464f-AF99-497D8CF17111")]
public sealed class MeasureGroupDimensionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(MeasureGroupDimension);

	public MeasureGroupDimension this[string cubeDimensionId] => (MeasureGroupDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public MeasureGroupDimension this[int index] => (MeasureGroupDimension)(object)((ModelComponentCollection)this)[index];

	internal MeasureGroupDimensionCollection(MeasureGroup parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public MeasureGroupDimension Find(string cubeDimensionId)
	{
		return (MeasureGroupDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(MeasureGroupDimension item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public RegularMeasureGroupDimension Add(string cubeDimensionId)
	{
		RegularMeasureGroupDimension regularMeasureGroupDimension = new RegularMeasureGroupDimension(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)regularMeasureGroupDimension);
		return regularMeasureGroupDimension;
	}

	public void Insert(int index, MeasureGroupDimension item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public RegularMeasureGroupDimension Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		RegularMeasureGroupDimension regularMeasureGroupDimension = new RegularMeasureGroupDimension(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)regularMeasureGroupDimension);
		return regularMeasureGroupDimension;
	}

	public void Remove(MeasureGroupDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MeasureGroupDimension item, bool cleanUp)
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

	public MeasureGroupDimension Move(int fromIndex, int toIndex)
	{
		return (MeasureGroupDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MeasureGroupDimension Move(string cubeDimensionId, int toIndex)
	{
		return (MeasureGroupDimension)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(MeasureGroupDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MeasureGroupDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(MeasureGroupDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
