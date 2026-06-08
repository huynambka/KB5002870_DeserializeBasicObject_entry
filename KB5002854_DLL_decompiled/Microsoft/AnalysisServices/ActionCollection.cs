using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("0700BE48-8C0A-447b-B2F9-6AEEFA3A937A")]
public sealed class ActionCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Action);

	public Action this[string id] => (Action)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Action this[int index] => (Action)(object)((ModelComponentCollection)this)[index];

	internal ActionCollection(Cube parent)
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

	public Action Find(string id)
	{
		return (Action)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Action GetByName(string name)
	{
		return (Action)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Action FindByName(string name)
	{
		return (Action)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Action item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public StandardAction Add(string name, string id)
	{
		StandardAction standardAction = new StandardAction(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)standardAction);
		return standardAction;
	}

	public StandardAction Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public StandardAction Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Action item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public StandardAction Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		StandardAction standardAction = new StandardAction(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)standardAction);
		return standardAction;
	}

	public StandardAction Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public StandardAction Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Action item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Action item, bool cleanUp)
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

	public Action Move(int fromIndex, int toIndex)
	{
		return (Action)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Action Move(string id, int toIndex)
	{
		return (Action)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Action item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Action item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Action item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
