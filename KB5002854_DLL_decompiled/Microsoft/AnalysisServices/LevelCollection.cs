using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4F938311-F1F4-40f6-B577-EF25C5581E71")]
public sealed class LevelCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Level);

	public Level this[string id] => (Level)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Level this[int index] => (Level)(object)((ModelComponentCollection)this)[index];

	internal LevelCollection(Hierarchy parent)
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

	public Level Find(string id)
	{
		return (Level)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Level GetByName(string name)
	{
		return (Level)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Level FindByName(string name)
	{
		return (Level)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Level item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Level Add(string name, string id)
	{
		Level level = new Level(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)level);
		return level;
	}

	public Level Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Level Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Level item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Level Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Level level = new Level(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)level);
		return level;
	}

	public Level Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Level Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Level item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Level item, bool cleanUp)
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

	public Level Move(int fromIndex, int toIndex)
	{
		return (Level)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Level Move(string id, int toIndex)
	{
		return (Level)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Level item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Level item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Level item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
