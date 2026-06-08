using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("C1AC4669-8692-4318-A4E8-DF97F160240C")]
public sealed class MeasureGroupAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(MeasureGroupAttribute);

	public MeasureGroupAttribute this[string attributeId] => (MeasureGroupAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public MeasureGroupAttribute this[int index] => (MeasureGroupAttribute)(object)((ModelComponentCollection)this)[index];

	internal MeasureGroupAttributeCollection(MeasureGroupDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public MeasureGroupAttribute Find(string attributeId)
	{
		return (MeasureGroupAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(MeasureGroupAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public MeasureGroupAttribute Add(string attributeId)
	{
		MeasureGroupAttribute measureGroupAttribute = new MeasureGroupAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)measureGroupAttribute);
		return measureGroupAttribute;
	}

	public void Insert(int index, MeasureGroupAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MeasureGroupAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MeasureGroupAttribute measureGroupAttribute = new MeasureGroupAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)measureGroupAttribute);
		return measureGroupAttribute;
	}

	public void Remove(MeasureGroupAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MeasureGroupAttribute item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string attributeId)
	{
		((ModelComponentCollection)this).Remove(attributeId, true);
	}

	public void Remove(string attributeId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(attributeId, cleanUp);
	}

	public MeasureGroupAttribute Move(int fromIndex, int toIndex)
	{
		return (MeasureGroupAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MeasureGroupAttribute Move(string attributeId, int toIndex)
	{
		return (MeasureGroupAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(MeasureGroupAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MeasureGroupAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(MeasureGroupAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
