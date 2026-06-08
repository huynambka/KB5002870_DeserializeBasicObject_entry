using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Guid("82327F54-5B82-44ee-A417-FE0CB6C54324")]
public sealed class CubeCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Cube);

	public Cube this[string id] => (Cube)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Cube this[int index] => (Cube)(object)((ModelComponentCollection)this)[index];

	internal CubeCollection(Database parent)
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

	public Cube Find(string id)
	{
		return (Cube)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Cube GetByName(string name)
	{
		return (Cube)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Cube FindByName(string name)
	{
		return (Cube)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Cube item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Cube Add(string name, string id)
	{
		Cube cube = new Cube(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)cube);
		return cube;
	}

	public Cube Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Cube Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Cube item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Cube Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Cube cube = new Cube(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)cube);
		return cube;
	}

	public Cube Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Cube Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Cube item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Cube item, bool cleanUp)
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

	public Cube Move(int fromIndex, int toIndex)
	{
		return (Cube)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Cube Move(string id, int toIndex)
	{
		return (Cube)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Cube item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Cube item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Cube item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public Cube AddNew(string key)
	{
		return (Cube)(object)((ModelComponentCollection)this).AddNew(key, typeof(Cube));
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public Cube AddNew(string name, string key)
	{
		return (Cube)(object)((ModelComponentCollection)this).AddNew(name, key, typeof(Cube));
	}

	public override bool CanAdd(ModelComponent item, out string error)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if ((int)((MajorObject)(Cube)(object)item).internalState == 1)
		{
			error = null;
			return true;
		}
		if (!((NamedComponentCollection)this).CanAdd(item, ref error))
		{
			return false;
		}
		if (!(item is Cube cube))
		{
			error = SR.Collections_AddingObjectOfInvalidType(((object)item).GetType().Name);
			return false;
		}
		Database database = (Database)(object)((ModelComponentCollection)this).Parent;
		if (database == null)
		{
			return true;
		}
		if ((int)((MajorObject)database).internalState == 1)
		{
			return true;
		}
		PerspectiveCollection perspectiveCollection = ((database == null) ? null : ((((ModelComponentCollection)database.Cubes).Count == 0) ? null : database.Cubes[0].Perspectives));
		if (perspectiveCollection == null)
		{
			return true;
		}
		foreach (Perspective item2 in (ModelComponentCollection)cube.Perspectives)
		{
			if (!((NamedComponentCollection)perspectiveCollection).IsValidID(((NamedComponent)item2).ID, ref error))
			{
				return false;
			}
			if (!((NamedComponentCollection)perspectiveCollection).IsValidName(((NamedComponent)item2).Name, ref error))
			{
				return false;
			}
		}
		return true;
	}

	public override bool IsValidName(string name, out string error)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		name = Utils.Trim(name);
		if (!((NamedComponentCollection)this).IsValidName(name, typeof(Cube), ref error))
		{
			return false;
		}
		Database database = (Database)(object)((ModelComponentCollection)this).Parent;
		if (database == null)
		{
			return true;
		}
		bool flag = (int)((MajorObject)database).InternalState == 0;
		foreach (Cube item in (ModelComponentCollection)database.Cubes)
		{
			if ((flag || ((MajorObject)item).IsLoaded) && ((NamedComponentCollection)item.Perspectives).ContainsName(name))
			{
				error = SR.CubeNameIsAlreadyUsedByAPerspective(name, ((NamedComponent)item).Name);
				return false;
			}
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		id = Utils.Trim(id);
		if (!((NamedComponentCollection)this).IsValidID(id, typeof(Cube), ref error))
		{
			return false;
		}
		Database database = (Database)(object)((ModelComponentCollection)this).Parent;
		if (database == null)
		{
			return true;
		}
		bool flag = (int)((MajorObject)database).InternalState == 0;
		foreach (Cube item in (ModelComponentCollection)database.Cubes)
		{
			if ((flag || ((MajorObject)item).IsLoaded) && item.Perspectives.Contains(id))
			{
				error = SR.CubeIDIsAlreadyUsedByAPerspective(id, ((NamedComponent)item).Name);
				return false;
			}
		}
		return true;
	}
}
