using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("F4204852-3D11-4e7f-AB20-3B8B482C5A6C")]
public sealed class MiningModelCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MiningModel);

	public MiningModel this[string id] => (MiningModel)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningModel this[int index] => (MiningModel)(object)((ModelComponentCollection)this)[index];

	internal MiningModelCollection(MiningStructure parent)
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

	public MiningModel Find(string id)
	{
		return (MiningModel)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningModel GetByName(string name)
	{
		return (MiningModel)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningModel FindByName(string name)
	{
		return (MiningModel)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MiningModel item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MiningModel Add(string name, string id)
	{
		MiningModel miningModel = new MiningModel(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)miningModel);
		return miningModel;
	}

	public MiningModel Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModel Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningModel item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MiningModel Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MiningModel miningModel = new MiningModel(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)miningModel);
		return miningModel;
	}

	public MiningModel Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModel Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningModel item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningModel item, bool cleanUp)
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

	public MiningModel Move(int fromIndex, int toIndex)
	{
		return (MiningModel)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningModel Move(string id, int toIndex)
	{
		return (MiningModel)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningModel item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningModel item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningModel item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public override bool IsValidName(string name, out string error)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (!((NamedComponentCollection)this).IsValidName(name, typeof(MiningModel), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is MiningStructure miningStructure))
		{
			return true;
		}
		bool flag = (int)((MajorObject)miningStructure).InternalState == 0;
		Database parentOrNull = miningStructure.ParentOrNull;
		if (parentOrNull == null)
		{
			return true;
		}
		MiningStructureCollection miningStructures = parentOrNull.MiningStructures;
		foreach (MiningStructure item in (ModelComponentCollection)miningStructures)
		{
			if (item != miningStructure && (flag || ((MajorObject)item).IsLoaded) && ((NamedComponentCollection)item.MiningModels).ContainsName(name))
			{
				error = SR.MiningModelNameIsAlreadyUsedInAnotherStructure(name, ((NamedComponent)item).Name);
				return false;
			}
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (!((NamedComponentCollection)this).IsValidID(id, typeof(MiningModel), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is MiningStructure miningStructure))
		{
			return true;
		}
		bool flag = (int)((MajorObject)miningStructure).InternalState == 0;
		Database parentOrNull = miningStructure.ParentOrNull;
		if (parentOrNull == null)
		{
			return true;
		}
		MiningStructureCollection miningStructures = parentOrNull.MiningStructures;
		foreach (MiningStructure item in (ModelComponentCollection)miningStructures)
		{
			if (item != miningStructure && (flag || ((MajorObject)item).IsLoaded) && item.MiningModels.Contains(id))
			{
				error = SR.MiningModelIDIsAlreadyUsedInAnotherStructure(id, ((NamedComponent)item).Name);
				return false;
			}
		}
		return true;
	}
}
