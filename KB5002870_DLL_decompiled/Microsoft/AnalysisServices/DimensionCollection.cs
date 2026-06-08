using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Guid("A99E1687-D325-4308-9347-38415CC5E043")]
public sealed class DimensionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Dimension);

	public Dimension this[string id] => (Dimension)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Dimension this[int index] => (Dimension)(object)((ModelComponentCollection)this)[index];

	internal DimensionCollection(Database parent)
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

	public Dimension Find(string id)
	{
		return (Dimension)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Dimension GetByName(string name)
	{
		return (Dimension)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Dimension FindByName(string name)
	{
		return (Dimension)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Dimension item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Dimension Add(string name, string id)
	{
		Dimension dimension = new Dimension(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)dimension);
		return dimension;
	}

	public Dimension Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Dimension Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Dimension item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Dimension Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Dimension dimension = new Dimension(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)dimension);
		return dimension;
	}

	public Dimension Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Dimension Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Dimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Dimension item, bool cleanUp)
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

	public Dimension Move(int fromIndex, int toIndex)
	{
		return (Dimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Dimension Move(string id, int toIndex)
	{
		return (Dimension)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Dimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Dimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Dimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public Dimension AddNew(string key)
	{
		return (Dimension)(object)((ModelComponentCollection)this).AddNew(key, typeof(Dimension));
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public Dimension AddNew(string name, string key)
	{
		return (Dimension)(object)((ModelComponentCollection)this).AddNew(name, key, typeof(Dimension));
	}
}
