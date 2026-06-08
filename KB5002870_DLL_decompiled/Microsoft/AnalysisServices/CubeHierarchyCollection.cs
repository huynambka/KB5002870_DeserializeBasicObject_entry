using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("76B25468-4425-4020-8BD7-2C20C4BE089F")]
public sealed class CubeHierarchyCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(CubeHierarchy);

	public CubeHierarchy this[string hierarchyId] => (CubeHierarchy)(object)((ModelComponentCollection)this).GetItem(hierarchyId, true, "HierarchyID");

	public CubeHierarchy this[int index] => (CubeHierarchy)(object)((ModelComponentCollection)this)[index];

	internal CubeHierarchyCollection(CubeDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public CubeHierarchy Find(string hierarchyId)
	{
		return (CubeHierarchy)(object)((ModelComponentCollection)this).GetItem(hierarchyId, false, (string)null);
	}

	public int Add(CubeHierarchy item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public CubeHierarchy Add(string hierarchyId)
	{
		CubeHierarchy cubeHierarchy = new CubeHierarchy(hierarchyId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)cubeHierarchy);
		return cubeHierarchy;
	}

	public void Insert(int index, CubeHierarchy item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CubeHierarchy Insert(int index, string hierarchyId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CubeHierarchy cubeHierarchy = new CubeHierarchy(hierarchyId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)cubeHierarchy);
		return cubeHierarchy;
	}

	public void Remove(CubeHierarchy item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CubeHierarchy item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string hierarchyId)
	{
		((ModelComponentCollection)this).Remove(hierarchyId, true);
	}

	public void Remove(string hierarchyId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(hierarchyId, cleanUp);
	}

	public CubeHierarchy Move(int fromIndex, int toIndex)
	{
		return (CubeHierarchy)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CubeHierarchy Move(string hierarchyId, int toIndex)
	{
		return (CubeHierarchy)(object)((ModelComponentCollection)this).Move(hierarchyId, toIndex);
	}

	public void Move(CubeHierarchy item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CubeHierarchy item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string hierarchyId)
	{
		return ((ModelComponentCollection)this).Contains(hierarchyId);
	}

	public int IndexOf(CubeHierarchy item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string hierarchyId)
	{
		return ((ModelComponentCollection)this).IndexOf(hierarchyId);
	}

	public CubeHierarchy Add(string hierarchyId, bool updateDependents)
	{
		CubeHierarchy cubeHierarchy = new CubeHierarchy(hierarchyId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)cubeHierarchy, updateDependents);
		return cubeHierarchy;
	}
}
