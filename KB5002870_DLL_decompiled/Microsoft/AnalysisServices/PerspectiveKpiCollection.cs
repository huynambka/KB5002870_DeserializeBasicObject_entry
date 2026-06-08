using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("5F57FF15-C507-47b2-BD7A-3CB299FA89C2")]
public sealed class PerspectiveKpiCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveKpi);

	public PerspectiveKpi this[string id] => (PerspectiveKpi)(object)((ModelComponentCollection)this).GetItem(id, true, "KpiID");

	public PerspectiveKpi this[int index] => (PerspectiveKpi)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveKpiCollection(Perspective parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveKpi Find(string id)
	{
		return (PerspectiveKpi)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public int Add(PerspectiveKpi item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveKpi Add(string id)
	{
		PerspectiveKpi perspectiveKpi = new PerspectiveKpi(id);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveKpi);
		return perspectiveKpi;
	}

	public void Insert(int index, PerspectiveKpi item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveKpi Insert(int index, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveKpi perspectiveKpi = new PerspectiveKpi(id);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveKpi);
		return perspectiveKpi;
	}

	public void Remove(PerspectiveKpi item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveKpi item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string id)
	{
		((ModelComponentCollection)this).Remove(id, true);
	}

	public void Remove(string id, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(id, cleanUp);
	}

	public PerspectiveKpi Move(int fromIndex, int toIndex)
	{
		return (PerspectiveKpi)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveKpi Move(string id, int toIndex)
	{
		return (PerspectiveKpi)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(PerspectiveKpi item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveKpi item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((ModelComponentCollection)this).Contains(id);
	}

	public int IndexOf(PerspectiveKpi item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((ModelComponentCollection)this).IndexOf(id);
	}
}
