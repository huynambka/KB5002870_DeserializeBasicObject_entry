using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("D5D7FEBF-29F4-4965-94BE-08A9F064637E")]
public sealed class PerspectiveMeasureCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveMeasure);

	public PerspectiveMeasure this[string measureId] => (PerspectiveMeasure)(object)((ModelComponentCollection)this).GetItem(measureId, true, "MeasureID");

	public PerspectiveMeasure this[int index] => (PerspectiveMeasure)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveMeasureCollection(PerspectiveMeasureGroup parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveMeasure Find(string measureId)
	{
		return (PerspectiveMeasure)(object)((ModelComponentCollection)this).GetItem(measureId, false, (string)null);
	}

	public int Add(PerspectiveMeasure item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveMeasure Add(string measureId)
	{
		PerspectiveMeasure perspectiveMeasure = new PerspectiveMeasure(measureId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveMeasure);
		return perspectiveMeasure;
	}

	public void Insert(int index, PerspectiveMeasure item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveMeasure Insert(int index, string measureId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveMeasure perspectiveMeasure = new PerspectiveMeasure(measureId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveMeasure);
		return perspectiveMeasure;
	}

	public void Remove(PerspectiveMeasure item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveMeasure item, bool cleanUp)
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

	public PerspectiveMeasure Move(int fromIndex, int toIndex)
	{
		return (PerspectiveMeasure)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveMeasure Move(string measureId, int toIndex)
	{
		return (PerspectiveMeasure)(object)((ModelComponentCollection)this).Move(measureId, toIndex);
	}

	public void Move(PerspectiveMeasure item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveMeasure item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string measureId)
	{
		return ((ModelComponentCollection)this).Contains(measureId);
	}

	public int IndexOf(PerspectiveMeasure item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string measureId)
	{
		return ((ModelComponentCollection)this).IndexOf(measureId);
	}
}
