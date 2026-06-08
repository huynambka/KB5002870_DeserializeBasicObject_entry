using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("A09ADC02-7F33-4961-9B6D-F37C2021CA29")]
public sealed class PerspectiveActionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveAction);

	public PerspectiveAction this[string actionId] => (PerspectiveAction)(object)((ModelComponentCollection)this).GetItem(actionId, true, "ActionID");

	public PerspectiveAction this[int index] => (PerspectiveAction)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveActionCollection(Perspective parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveAction Find(string actionId)
	{
		return (PerspectiveAction)(object)((ModelComponentCollection)this).GetItem(actionId, false, (string)null);
	}

	public int Add(PerspectiveAction item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveAction Add(string actionId)
	{
		PerspectiveAction perspectiveAction = new PerspectiveAction(actionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveAction);
		return perspectiveAction;
	}

	public void Insert(int index, PerspectiveAction item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveAction Insert(int index, string actionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveAction perspectiveAction = new PerspectiveAction(actionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveAction);
		return perspectiveAction;
	}

	public void Remove(PerspectiveAction item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveAction item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string actionId)
	{
		((ModelComponentCollection)this).Remove(actionId, true);
	}

	public void Remove(string actionId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(actionId, cleanUp);
	}

	public PerspectiveAction Move(int fromIndex, int toIndex)
	{
		return (PerspectiveAction)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveAction Move(string actionId, int toIndex)
	{
		return (PerspectiveAction)(object)((ModelComponentCollection)this).Move(actionId, toIndex);
	}

	public void Move(PerspectiveAction item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveAction item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string actionId)
	{
		return ((ModelComponentCollection)this).Contains(actionId);
	}

	public int IndexOf(PerspectiveAction item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string actionId)
	{
		return ((ModelComponentCollection)this).IndexOf(actionId);
	}
}
