using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("FFE90C91-DE8B-4583-A9F1-1741AF67702C")]
public sealed class DimensionPermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(DimensionPermission);

	public DimensionPermission this[string id] => (DimensionPermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public DimensionPermission this[int index] => (DimensionPermission)(object)((ModelComponentCollection)this)[index];

	internal DimensionPermissionCollection(Dimension parent)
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

	public DimensionPermission Find(string id)
	{
		return (DimensionPermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public DimensionPermission GetByName(string name)
	{
		return (DimensionPermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public DimensionPermission FindByName(string name)
	{
		return (DimensionPermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public DimensionPermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(DimensionPermission).Name);
		}
		foreach (DimensionPermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(DimensionPermission).Name);
	}

	public DimensionPermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (DimensionPermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(DimensionPermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public DimensionPermission Add(string roleId, string name, string id)
	{
		DimensionPermission dimensionPermission = new DimensionPermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)dimensionPermission);
		return dimensionPermission;
	}

	public DimensionPermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DimensionPermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, DimensionPermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public DimensionPermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DimensionPermission dimensionPermission = new DimensionPermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)dimensionPermission);
		return dimensionPermission;
	}

	public DimensionPermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DimensionPermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(DimensionPermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(DimensionPermission item, bool cleanUp)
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

	public DimensionPermission Move(int fromIndex, int toIndex)
	{
		return (DimensionPermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public DimensionPermission Move(string id, int toIndex)
	{
		return (DimensionPermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(DimensionPermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(DimensionPermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(DimensionPermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
