using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("7DF11866-31F5-48a8-BECA-8D16BF4F570F")]
public sealed class DatabasePermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(DatabasePermission);

	public DatabasePermission this[string id] => (DatabasePermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public DatabasePermission this[int index] => (DatabasePermission)(object)((ModelComponentCollection)this)[index];

	internal DatabasePermissionCollection(Database parent)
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

	public DatabasePermission Find(string id)
	{
		return (DatabasePermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public DatabasePermission GetByName(string name)
	{
		return (DatabasePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public DatabasePermission FindByName(string name)
	{
		return (DatabasePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public DatabasePermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(DatabasePermission).Name);
		}
		foreach (DatabasePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(DatabasePermission).Name);
	}

	public DatabasePermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (DatabasePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(DatabasePermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public DatabasePermission Add(string roleId, string name, string id)
	{
		DatabasePermission databasePermission = new DatabasePermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)databasePermission);
		return databasePermission;
	}

	public DatabasePermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DatabasePermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, DatabasePermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public DatabasePermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DatabasePermission databasePermission = new DatabasePermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)databasePermission);
		return databasePermission;
	}

	public DatabasePermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DatabasePermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(DatabasePermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(DatabasePermission item, bool cleanUp)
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

	public DatabasePermission Move(int fromIndex, int toIndex)
	{
		return (DatabasePermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public DatabasePermission Move(string id, int toIndex)
	{
		return (DatabasePermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(DatabasePermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(DatabasePermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(DatabasePermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
