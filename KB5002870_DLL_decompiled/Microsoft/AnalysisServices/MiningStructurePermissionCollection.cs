using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("FDBC5786-386B-4371-8C83-9182698FDF87")]
public sealed class MiningStructurePermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MiningStructurePermission);

	public MiningStructurePermission this[string id] => (MiningStructurePermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningStructurePermission this[int index] => (MiningStructurePermission)(object)((ModelComponentCollection)this)[index];

	internal MiningStructurePermissionCollection(MiningStructure parent)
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

	public MiningStructurePermission Find(string id)
	{
		return (MiningStructurePermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningStructurePermission GetByName(string name)
	{
		return (MiningStructurePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningStructurePermission FindByName(string name)
	{
		return (MiningStructurePermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public MiningStructurePermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(MiningStructurePermission).Name);
		}
		foreach (MiningStructurePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(MiningStructurePermission).Name);
	}

	public MiningStructurePermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (MiningStructurePermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(MiningStructurePermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MiningStructurePermission Add(string roleId, string name, string id)
	{
		MiningStructurePermission miningStructurePermission = new MiningStructurePermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)miningStructurePermission);
		return miningStructurePermission;
	}

	public MiningStructurePermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningStructurePermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningStructurePermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MiningStructurePermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MiningStructurePermission miningStructurePermission = new MiningStructurePermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)miningStructurePermission);
		return miningStructurePermission;
	}

	public MiningStructurePermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningStructurePermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningStructurePermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningStructurePermission item, bool cleanUp)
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

	public MiningStructurePermission Move(int fromIndex, int toIndex)
	{
		return (MiningStructurePermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningStructurePermission Move(string id, int toIndex)
	{
		return (MiningStructurePermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningStructurePermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningStructurePermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningStructurePermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
