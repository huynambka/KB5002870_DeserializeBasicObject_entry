using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("E68E368A-5BBB-4b37-922A-03F099FEAA3F")]
public sealed class RoleCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Role);

	public Role this[string id] => (Role)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Role this[int index] => (Role)(object)((ModelComponentCollection)this)[index];

	internal RoleCollection(Server parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal RoleCollection(Database parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, ref error);
	}

	internal override bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(id, type, ref error);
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

	public Role Find(string id)
	{
		return (Role)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Role GetByName(string name)
	{
		return (Role)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Role FindByName(string name)
	{
		return (Role)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Role item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Role Add(string name, string id)
	{
		Role role = new Role(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)role);
		return role;
	}

	public Role Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Role Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Role item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Role Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Role role = new Role(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)role);
		return role;
	}

	public Role Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Role Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Role item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Role item, bool cleanUp)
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

	public Role Move(int fromIndex, int toIndex)
	{
		return (Role)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Role Move(string id, int toIndex)
	{
		return (Role)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Role item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Role item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Role item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
