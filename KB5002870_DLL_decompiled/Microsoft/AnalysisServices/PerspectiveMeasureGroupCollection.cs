using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4CD5DD96-2BC0-497b-BA28-13EB66790535")]
public sealed class PerspectiveMeasureGroupCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveMeasureGroup);

	public PerspectiveMeasureGroup this[string measureGroupId] => (PerspectiveMeasureGroup)(object)((ModelComponentCollection)this).GetItem(measureGroupId, true, "MeasureGroupID");

	public PerspectiveMeasureGroup this[int index] => (PerspectiveMeasureGroup)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveMeasureGroupCollection(Perspective parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveMeasureGroup Find(string measureGroupId)
	{
		return (PerspectiveMeasureGroup)(object)((ModelComponentCollection)this).GetItem(measureGroupId, false, (string)null);
	}

	public int Add(PerspectiveMeasureGroup item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveMeasureGroup Add(string measureGroupId)
	{
		PerspectiveMeasureGroup perspectiveMeasureGroup = new PerspectiveMeasureGroup(measureGroupId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveMeasureGroup);
		return perspectiveMeasureGroup;
	}

	public void Insert(int index, PerspectiveMeasureGroup item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveMeasureGroup Insert(int index, string measureGroupId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveMeasureGroup perspectiveMeasureGroup = new PerspectiveMeasureGroup(measureGroupId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveMeasureGroup);
		return perspectiveMeasureGroup;
	}

	public void Remove(PerspectiveMeasureGroup item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveMeasureGroup item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string measureGroupId)
	{
		((ModelComponentCollection)this).Remove(measureGroupId, true);
	}

	public void Remove(string measureGroupId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(measureGroupId, cleanUp);
	}

	public PerspectiveMeasureGroup Move(int fromIndex, int toIndex)
	{
		return (PerspectiveMeasureGroup)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveMeasureGroup Move(string measureGroupId, int toIndex)
	{
		return (PerspectiveMeasureGroup)(object)((ModelComponentCollection)this).Move(measureGroupId, toIndex);
	}

	public void Move(PerspectiveMeasureGroup item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveMeasureGroup item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string measureGroupId)
	{
		return ((ModelComponentCollection)this).Contains(measureGroupId);
	}

	public int IndexOf(PerspectiveMeasureGroup item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string measureGroupId)
	{
		return ((ModelComponentCollection)this).IndexOf(measureGroupId);
	}
}
