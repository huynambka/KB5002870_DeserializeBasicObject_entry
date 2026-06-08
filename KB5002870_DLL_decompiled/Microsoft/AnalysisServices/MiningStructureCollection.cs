using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices;

[Guid("48E822F6-5451-47bd-901C-4E9D8E88E17D")]
public sealed class MiningStructureCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MiningStructure);

	public MiningStructure this[string id] => (MiningStructure)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningStructure this[int index] => (MiningStructure)(object)((ModelComponentCollection)this)[index];

	internal MiningStructureCollection(Database parent)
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

	public MiningStructure Find(string id)
	{
		return (MiningStructure)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningStructure GetByName(string name)
	{
		return (MiningStructure)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningStructure FindByName(string name)
	{
		return (MiningStructure)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MiningStructure item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MiningStructure Add(string name, string id)
	{
		MiningStructure miningStructure = new MiningStructure(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)miningStructure);
		return miningStructure;
	}

	public MiningStructure Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningStructure Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningStructure item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MiningStructure Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MiningStructure miningStructure = new MiningStructure(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)miningStructure);
		return miningStructure;
	}

	public MiningStructure Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningStructure Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningStructure item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningStructure item, bool cleanUp)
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

	public MiningStructure Move(int fromIndex, int toIndex)
	{
		return (MiningStructure)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningStructure Move(string id, int toIndex)
	{
		return (MiningStructure)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningStructure item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningStructure item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningStructure item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public MiningStructure AddNew(string key)
	{
		return (MiningStructure)(object)((ModelComponentCollection)this).AddNew(key, typeof(MiningStructure));
	}

	[StrongNameIdentityPermission(SecurityAction.LinkDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
	public MiningStructure AddNew(string name, string key)
	{
		return (MiningStructure)(object)((ModelComponentCollection)this).AddNew(name, key, typeof(MiningStructure));
	}

	public override bool CanAdd(ModelComponent item, out string error)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if ((int)((MajorObject)(MiningStructure)(object)item).internalState == 1)
		{
			error = null;
			return true;
		}
		if (!((NamedComponentCollection)this).CanAdd(item, ref error))
		{
			return false;
		}
		if (!(item is MiningStructure miningStructure))
		{
			error = SR.Collections_AddingObjectOfInvalidType(((object)item).GetType().Name);
			return false;
		}
		Database database = (Database)(object)((ModelComponentCollection)this).Parent;
		if (database == null)
		{
			return false;
		}
		bool flag = (int)((MajorObject)database).InternalState == 0;
		MiningModelCollection miningModelCollection = null;
		foreach (MiningStructure item2 in (ModelComponentCollection)this)
		{
			if (flag || ((MajorObject)item2).IsLoaded)
			{
				miningModelCollection = item2.MiningModels;
				break;
			}
		}
		if (miningModelCollection == null)
		{
			return true;
		}
		foreach (MiningModel item3 in (ModelComponentCollection)miningStructure.MiningModels)
		{
			if (!((NamedComponentCollection)miningModelCollection).IsValidID(((NamedComponent)item3).ID, ref error))
			{
				return false;
			}
			if (!((NamedComponentCollection)miningModelCollection).IsValidName(((NamedComponent)item3).Name, ref error))
			{
				return false;
			}
		}
		return true;
	}
}
