using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("6EDCDAFE-1E72-405b-9AA5-1494A78A207E")]
public sealed class CellPermissionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(CellPermission);

	public CellPermission this[CellPermissionAccess access] => (CellPermission)(object)((ModelComponentCollection)this).GetItem(access.ToString(), true, "Access");

	public CellPermission this[int index] => (CellPermission)(object)((ModelComponentCollection)this)[index];

	internal CellPermissionCollection(CubePermission parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public CellPermission Find(CellPermissionAccess access)
	{
		return (CellPermission)(object)((ModelComponentCollection)this).GetItem(access.ToString(), false, (string)null);
	}

	public int Add(CellPermission item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public CellPermission Add(CellPermissionAccess access)
	{
		CellPermission cellPermission = new CellPermission(access);
		((ModelComponentCollection)this).Add((ModelComponent)(object)cellPermission);
		return cellPermission;
	}

	public void Insert(int index, CellPermission item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CellPermission Insert(int index, CellPermissionAccess access)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CellPermission cellPermission = new CellPermission(access);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)cellPermission);
		return cellPermission;
	}

	public void Remove(CellPermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CellPermission item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(CellPermissionAccess access)
	{
		((ModelComponentCollection)this).Remove(access.ToString(), true);
	}

	public void Remove(CellPermissionAccess access, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(access.ToString(), cleanUp);
	}

	public CellPermission Move(int fromIndex, int toIndex)
	{
		return (CellPermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CellPermission Move(CellPermissionAccess access, int toIndex)
	{
		return (CellPermission)(object)((ModelComponentCollection)this).Move(access.ToString(), toIndex);
	}

	public void Move(CellPermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CellPermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(CellPermissionAccess access)
	{
		return ((ModelComponentCollection)this).Contains(access.ToString());
	}

	public int IndexOf(CellPermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(CellPermissionAccess access)
	{
		return ((ModelComponentCollection)this).IndexOf(access.ToString());
	}
}
