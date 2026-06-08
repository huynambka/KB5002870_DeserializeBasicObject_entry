using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("961B65D6-FC2F-4cb4-B1FB-7985A67377A5")]
public sealed class MiningModelPermissionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MiningModelPermission);

	public MiningModelPermission this[string id] => (MiningModelPermission)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningModelPermission this[int index] => (MiningModelPermission)(object)((ModelComponentCollection)this)[index];

	internal MiningModelPermissionCollection(MiningModel parent)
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

	public MiningModelPermission Find(string id)
	{
		return (MiningModelPermission)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningModelPermission GetByName(string name)
	{
		return (MiningModelPermission)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningModelPermission FindByName(string name)
	{
		return (MiningModelPermission)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public MiningModelPermission GetByRole(string roleId)
	{
		if (roleId == null)
		{
			throw Utils.CreateItemNotFoundException(null, "RoleID", typeof(MiningModelPermission).Name);
		}
		foreach (MiningModelPermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		throw Utils.CreateItemNotFoundException(roleId, "RoleID", typeof(MiningModelPermission).Name);
	}

	public MiningModelPermission FindByRole(string roleId)
	{
		if (roleId == null)
		{
			return null;
		}
		foreach (MiningModelPermission item in (ModelComponentCollection)this)
		{
			if (Utils.AreIDsEqual(item.RoleID, roleId))
			{
				return item;
			}
		}
		return null;
	}

	public int Add(MiningModelPermission item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MiningModelPermission Add(string roleId, string name, string id)
	{
		MiningModelPermission miningModelPermission = new MiningModelPermission(roleId, name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)miningModelPermission);
		return miningModelPermission;
	}

	public MiningModelPermission Add(string roleId, string name)
	{
		return Add(roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModelPermission Add(string roleId)
	{
		return Add(roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningModelPermission item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MiningModelPermission Insert(int index, string roleId, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MiningModelPermission miningModelPermission = new MiningModelPermission(roleId, name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)miningModelPermission);
		return miningModelPermission;
	}

	public MiningModelPermission Insert(int index, string roleId, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModelPermission Insert(int index, string roleId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, roleId, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningModelPermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningModelPermission item, bool cleanUp)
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

	public MiningModelPermission Move(int fromIndex, int toIndex)
	{
		return (MiningModelPermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningModelPermission Move(string id, int toIndex)
	{
		return (MiningModelPermission)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningModelPermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningModelPermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningModelPermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
