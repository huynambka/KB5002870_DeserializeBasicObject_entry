using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BDBCE8F7-6617-4fe0-97D4-9B4C7ECDD30C")]
public sealed class CubePermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(CubePermission);

	public CubePermission this[string id] => (CubePermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public CubePermission this[int index] => (CubePermission)(object)((ModelComponentCollection)this)[index];

	internal CubePermissionCollection(Cube parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
	}

	internal override bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(id, type, out error);
	}

	internal override string GetSyntacticallyValidName(string namePrefix, Type type, ModelType modelType, int compatibilityLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.GetSyntacticallyValidName(namePrefix, type, modelType, compatibilityLevel);
	}

	internal override string GetSyntacticallyValidID(string idPrefix, Type type)
	{
		return Utils.GetSyntacticallyValidID(idPrefix, type);
	}

	public CubePermission Find(string id)
	{
		return (CubePermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public CubePermission GetByName(string name)
	{
		return (CubePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public CubePermission FindByName(string name)
	{
		return (CubePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public CubePermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(CubePermission).Name);
		}
		foreach (CubePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(CubePermission).Name);
	}

	public CubePermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (CubePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(CubePermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public CubePermission Add(string roleId, string name, string id)
	{
		CubePermission cubePermission = new CubePermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)cubePermission);
		return cubePermission;
	}

	public CubePermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public CubePermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, CubePermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CubePermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CubePermission cubePermission = new CubePermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)cubePermission);
		return cubePermission;
	}

	public CubePermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public CubePermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(CubePermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CubePermission item, bool cleanUp)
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

	public CubePermission Move(int fromIndex, int toIndex)
	{
		return (CubePermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CubePermission Move(string id, int toIndex)
	{
		return (CubePermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(CubePermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CubePermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(CubePermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
