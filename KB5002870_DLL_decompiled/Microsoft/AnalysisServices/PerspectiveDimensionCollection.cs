using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("B85775C3-4E48-4d77-A134-9ACE4A55EF77")]
public sealed class PerspectiveDimensionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveDimension);

	public PerspectiveDimension this[string cubeDimensionId] => (PerspectiveDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public PerspectiveDimension this[int index] => (PerspectiveDimension)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveDimensionCollection(Perspective parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveDimension Find(string cubeDimensionId)
	{
		return (PerspectiveDimension)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(PerspectiveDimension item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveDimension Add(string cubeDimensionId)
	{
		PerspectiveDimension perspectiveDimension = new PerspectiveDimension(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveDimension);
		return perspectiveDimension;
	}

	public void Insert(int index, PerspectiveDimension item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveDimension Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveDimension perspectiveDimension = new PerspectiveDimension(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveDimension);
		return perspectiveDimension;
	}

	public void Remove(PerspectiveDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveDimension item, bool cleanUp)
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

	public PerspectiveDimension Move(int fromIndex, int toIndex)
	{
		return (PerspectiveDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveDimension Move(string cubeDimensionId, int toIndex)
	{
		return (PerspectiveDimension)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(PerspectiveDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(PerspectiveDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
