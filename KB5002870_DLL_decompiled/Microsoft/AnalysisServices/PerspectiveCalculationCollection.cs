using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("B811B01F-DBDF-44b8-BA4F-09708BEF1146")]
public sealed class PerspectiveCalculationCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveCalculation);

	public PerspectiveCalculation this[string name] => (PerspectiveCalculation)(object)((ModelComponentCollection)this).GetItem(name, true, "Name");

	public PerspectiveCalculation this[int index] => (PerspectiveCalculation)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveCalculationCollection(Perspective parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveCalculation Find(string name)
	{
		return (PerspectiveCalculation)(object)((ModelComponentCollection)this).GetItem(name, false, (string)null);
	}

	public int Add(PerspectiveCalculation item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveCalculation Add(string name)
	{
		PerspectiveCalculation perspectiveCalculation = new PerspectiveCalculation(name);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveCalculation);
		return perspectiveCalculation;
	}

	public void Insert(int index, PerspectiveCalculation item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveCalculation Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveCalculation perspectiveCalculation = new PerspectiveCalculation(name);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveCalculation);
		return perspectiveCalculation;
	}

	public void Remove(PerspectiveCalculation item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveCalculation item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string name)
	{
		((ModelComponentCollection)this).Remove(name, true);
	}

	public void Remove(string name, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(name, cleanUp);
	}

	public PerspectiveCalculation Move(int fromIndex, int toIndex)
	{
		return (PerspectiveCalculation)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveCalculation Move(string name, int toIndex)
	{
		return (PerspectiveCalculation)(object)((ModelComponentCollection)this).Move(name, toIndex);
	}

	public void Move(PerspectiveCalculation item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveCalculation item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string name)
	{
		return ((ModelComponentCollection)this).Contains(name);
	}

	public int IndexOf(PerspectiveCalculation item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string name)
	{
		return ((ModelComponentCollection)this).IndexOf(name);
	}

	public PerspectiveCalculation Add(string name, PerspectiveCalculationType type)
	{
		PerspectiveCalculation perspectiveCalculation = new PerspectiveCalculation(name, type);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveCalculation);
		return perspectiveCalculation;
	}

	public PerspectiveCalculation Insert(int index, string name, PerspectiveCalculationType type)
	{
		PerspectiveCalculation perspectiveCalculation = new PerspectiveCalculation(name, type);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveCalculation);
		return perspectiveCalculation;
	}
}
