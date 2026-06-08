using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("3DE3E999-0938-48e8-B7C8-3BB62635EB66")]
public sealed class HierarchyCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Hierarchy);

	public Hierarchy this[string id] => (Hierarchy)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Hierarchy this[int index] => (Hierarchy)(object)((ModelComponentCollection)this)[index];

	internal HierarchyCollection(Dimension parent)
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

	public Hierarchy Find(string id)
	{
		return (Hierarchy)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Hierarchy GetByName(string name)
	{
		return (Hierarchy)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Hierarchy FindByName(string name)
	{
		return (Hierarchy)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Hierarchy item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Hierarchy Add(string name, string id)
	{
		Hierarchy hierarchy = new Hierarchy(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)hierarchy);
		return hierarchy;
	}

	public Hierarchy Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Hierarchy Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Hierarchy item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Hierarchy Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Hierarchy hierarchy = new Hierarchy(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)hierarchy);
		return hierarchy;
	}

	public Hierarchy Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Hierarchy Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Hierarchy item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Hierarchy item, bool cleanUp)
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

	public Hierarchy Move(int fromIndex, int toIndex)
	{
		return (Hierarchy)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Hierarchy Move(string id, int toIndex)
	{
		return (Hierarchy)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Hierarchy item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Hierarchy item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Hierarchy item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public Hierarchy Add(string name, bool updateDependents)
	{
		Hierarchy hierarchy = new Hierarchy(name, ((NamedComponentCollection)this).GetNewID(name));
		((ModelComponentCollection)this).Add((ModelComponent)(object)hierarchy, updateDependents);
		return hierarchy;
	}

	public override bool IsValidName(string name, out string error)
	{
		if (!((NamedComponentCollection)this).IsValidName(name, typeof(Hierarchy), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is Dimension dimension))
		{
			return true;
		}
		DimensionAttribute dimensionAttribute = dimension.Attributes.FindByName(name);
		if (dimensionAttribute != null && dimensionAttribute.AttributeHierarchyEnabled)
		{
			error = SR.HierarchyNameIsAlreadyUsedByAnAttribute;
			return false;
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		if (!((NamedComponentCollection)this).IsValidID(id, typeof(Hierarchy), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is Dimension dimension))
		{
			return true;
		}
		if (dimension.Attributes.Contains(id))
		{
			error = SR.HierarchyIDIsAlreadyUsedByAnAttribute;
			return false;
		}
		return true;
	}
}
