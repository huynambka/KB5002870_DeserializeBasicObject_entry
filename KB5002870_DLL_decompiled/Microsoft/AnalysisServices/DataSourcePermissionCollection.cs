using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("D8B434FD-107D-4326-AD28-6538C6A2313D")]
public sealed class DataSourcePermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(DataSourcePermission);

	public DataSourcePermission this[string id] => (DataSourcePermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public DataSourcePermission this[int index] => (DataSourcePermission)(object)((ModelComponentCollection)this)[index];

	internal DataSourcePermissionCollection(DataSource parent)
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

	public DataSourcePermission Find(string id)
	{
		return (DataSourcePermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public DataSourcePermission GetByName(string name)
	{
		return (DataSourcePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public DataSourcePermission FindByName(string name)
	{
		return (DataSourcePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public DataSourcePermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(DataSourcePermission).Name);
		}
		foreach (DataSourcePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(DataSourcePermission).Name);
	}

	public DataSourcePermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (DataSourcePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(DataSourcePermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public DataSourcePermission Add(string roleId, string name, string id)
	{
		DataSourcePermission dataSourcePermission = new DataSourcePermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)dataSourcePermission);
		return dataSourcePermission;
	}

	public DataSourcePermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DataSourcePermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, DataSourcePermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public DataSourcePermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DataSourcePermission dataSourcePermission = new DataSourcePermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)dataSourcePermission);
		return dataSourcePermission;
	}

	public DataSourcePermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DataSourcePermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(DataSourcePermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(DataSourcePermission item, bool cleanUp)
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

	public DataSourcePermission Move(int fromIndex, int toIndex)
	{
		return (DataSourcePermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public DataSourcePermission Move(string id, int toIndex)
	{
		return (DataSourcePermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(DataSourcePermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(DataSourcePermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(DataSourcePermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
