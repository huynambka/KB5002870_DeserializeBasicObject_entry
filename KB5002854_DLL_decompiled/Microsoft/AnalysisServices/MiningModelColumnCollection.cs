using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("F0C57CDF-CEBC-4bc6-804B-2593A730C185")]
public sealed class MiningModelColumnCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(MiningModelColumn);

	public MiningModelColumn this[string id] => (MiningModelColumn)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MiningModelColumn this[int index] => (MiningModelColumn)(object)((ModelComponentCollection)this)[index];

	internal MiningModelColumnCollection(MiningModel parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
	}

	internal MiningModelColumnCollection(MiningModelColumn parent)
		: base((IModelComponent)(object)parent)
	{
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

	public MiningModelColumn Find(string id)
	{
		return (MiningModelColumn)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MiningModelColumn GetByName(string name)
	{
		return (MiningModelColumn)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MiningModelColumn FindByName(string name)
	{
		return (MiningModelColumn)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MiningModelColumn item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public MiningModelColumn Add(string name, string id)
	{
		MiningModelColumn miningModelColumn = new MiningModelColumn(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)miningModelColumn);
		return miningModelColumn;
	}

	public MiningModelColumn Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModelColumn Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MiningModelColumn item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MiningModelColumn Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MiningModelColumn miningModelColumn = new MiningModelColumn(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)miningModelColumn);
		return miningModelColumn;
	}

	public MiningModelColumn Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MiningModelColumn Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MiningModelColumn item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MiningModelColumn item, bool cleanUp)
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

	public MiningModelColumn Move(int fromIndex, int toIndex)
	{
		return (MiningModelColumn)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MiningModelColumn Move(string id, int toIndex)
	{
		return (MiningModelColumn)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MiningModelColumn item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MiningModelColumn item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MiningModelColumn item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public MiningModelColumn FindDerivedColumn(string sourceColumnId)
	{
		for (int i = 0; i < ((ModelComponentCollection)this).Count; i++)
		{
			MiningModelColumn miningModelColumn = this[i];
			if (string.Compare(sourceColumnId, miningModelColumn.SourceColumnID, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return miningModelColumn;
			}
		}
		return null;
	}
}
