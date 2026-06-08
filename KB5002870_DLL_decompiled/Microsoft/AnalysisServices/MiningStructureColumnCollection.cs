using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("E59C00C9-ED0B-49ec-97E3-7D543D1D190D")]
public sealed class MiningStructureColumnCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(MiningStructureColumn);

	public MiningStructureColumn this[string id] => (MiningStructureColumn)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningStructureColumn this[int index] => (MiningStructureColumn)(object)((ModelComponentCollection)this)[index];

	internal MiningStructureColumnCollection(MiningStructure parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal MiningStructureColumnCollection(MiningStructureColumn parent)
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

	public MiningStructureColumn Find(string id)
	{
		return (MiningStructureColumn)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningStructureColumn GetByName(string name)
	{
		return (MiningStructureColumn)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningStructureColumn FindByName(string name)
	{
		return (MiningStructureColumn)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MiningStructureColumn item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public ScalarMiningStructureColumn Add(string name, string id)
	{
		ScalarMiningStructureColumn scalarMiningStructureColumn = new ScalarMiningStructureColumn(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)scalarMiningStructureColumn);
		return scalarMiningStructureColumn;
	}

	public ScalarMiningStructureColumn Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public ScalarMiningStructureColumn Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningStructureColumn item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public ScalarMiningStructureColumn Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		ScalarMiningStructureColumn scalarMiningStructureColumn = new ScalarMiningStructureColumn(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)scalarMiningStructureColumn);
		return scalarMiningStructureColumn;
	}

	public ScalarMiningStructureColumn Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public ScalarMiningStructureColumn Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningStructureColumn item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningStructureColumn item, bool cleanUp)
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

	public MiningStructureColumn Move(int fromIndex, int toIndex)
	{
		return (MiningStructureColumn)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningStructureColumn Move(string id, int toIndex)
	{
		return (MiningStructureColumn)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningStructureColumn item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningStructureColumn item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningStructureColumn item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
