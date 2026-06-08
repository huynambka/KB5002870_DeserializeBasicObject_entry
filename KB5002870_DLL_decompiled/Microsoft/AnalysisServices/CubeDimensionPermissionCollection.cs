using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("A55A629A-E1D9-492f-AE40-4F225C9F1A23")]
public sealed class CubeDimensionPermissionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(CubeDimensionPermission);

	public CubeDimensionPermission this[string cubeDimensionId] => (CubeDimensionPermission)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, true, "CubeDimensionID");

	public CubeDimensionPermission this[int index] => (CubeDimensionPermission)(object)((ModelComponentCollection)this)[index];

	internal CubeDimensionPermissionCollection(CubePermission parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public CubeDimensionPermission Find(string cubeDimensionId)
	{
		return (CubeDimensionPermission)(object)((ModelComponentCollection)this).GetItem(cubeDimensionId, false, (string)null);
	}

	public int Add(CubeDimensionPermission item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public CubeDimensionPermission Add(string cubeDimensionId)
	{
		CubeDimensionPermission cubeDimensionPermission = new CubeDimensionPermission(cubeDimensionId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)cubeDimensionPermission);
		return cubeDimensionPermission;
	}

	public void Insert(int index, CubeDimensionPermission item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CubeDimensionPermission Insert(int index, string cubeDimensionId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CubeDimensionPermission cubeDimensionPermission = new CubeDimensionPermission(cubeDimensionId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)cubeDimensionPermission);
		return cubeDimensionPermission;
	}

	public void Remove(CubeDimensionPermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CubeDimensionPermission item, bool cleanUp)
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

	public CubeDimensionPermission Move(int fromIndex, int toIndex)
	{
		return (CubeDimensionPermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CubeDimensionPermission Move(string cubeDimensionId, int toIndex)
	{
		return (CubeDimensionPermission)(object)((ModelComponentCollection)this).Move(cubeDimensionId, toIndex);
	}

	public void Move(CubeDimensionPermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CubeDimensionPermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).Contains(cubeDimensionId);
	}

	public int IndexOf(CubeDimensionPermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string cubeDimensionId)
	{
		return ((ModelComponentCollection)this).IndexOf(cubeDimensionId);
	}
}
