using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("1E13040E-067F-4189-B0D0-FBFC30F28B62")]
public sealed class PerspectiveHierarchyCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveHierarchy);

	public PerspectiveHierarchy this[string hierarchyId] => (PerspectiveHierarchy)(object)((ModelComponentCollection)this).GetItem(hierarchyId, true, "HierarchyID");

	public PerspectiveHierarchy this[int index] => (PerspectiveHierarchy)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveHierarchyCollection(PerspectiveDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveHierarchy Find(string hierarchyId)
	{
		return (PerspectiveHierarchy)(object)((ModelComponentCollection)this).GetItem(hierarchyId, false, (string)null);
	}

	public int Add(PerspectiveHierarchy item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveHierarchy Add(string hierarchyId)
	{
		PerspectiveHierarchy perspectiveHierarchy = new PerspectiveHierarchy(hierarchyId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveHierarchy);
		return perspectiveHierarchy;
	}

	public void Insert(int index, PerspectiveHierarchy item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveHierarchy Insert(int index, string hierarchyId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveHierarchy perspectiveHierarchy = new PerspectiveHierarchy(hierarchyId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveHierarchy);
		return perspectiveHierarchy;
	}

	public void Remove(PerspectiveHierarchy item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveHierarchy item, bool cleanUp)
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

	public PerspectiveHierarchy Move(int fromIndex, int toIndex)
	{
		return (PerspectiveHierarchy)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveHierarchy Move(string hierarchyId, int toIndex)
	{
		return (PerspectiveHierarchy)(object)((ModelComponentCollection)this).Move(hierarchyId, toIndex);
	}

	public void Move(PerspectiveHierarchy item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveHierarchy item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string hierarchyId)
	{
		return ((ModelComponentCollection)this).Contains(hierarchyId);
	}

	public int IndexOf(PerspectiveHierarchy item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string hierarchyId)
	{
		return ((ModelComponentCollection)this).IndexOf(hierarchyId);
	}
}
