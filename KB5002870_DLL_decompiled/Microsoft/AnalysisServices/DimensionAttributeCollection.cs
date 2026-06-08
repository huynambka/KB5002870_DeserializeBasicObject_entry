using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("0786AADE-B854-4f09-8EC0-AF5AA2075EFD")]
public sealed class DimensionAttributeCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(DimensionAttribute);

	public DimensionAttribute this[string id] => (DimensionAttribute)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public DimensionAttribute this[int index] => (DimensionAttribute)(object)((ModelComponentCollection)this)[index];

	internal DimensionAttributeCollection(Dimension parent)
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

	public DimensionAttribute Find(string id)
	{
		return (DimensionAttribute)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public DimensionAttribute GetByName(string name)
	{
		return (DimensionAttribute)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public DimensionAttribute FindByName(string name)
	{
		return (DimensionAttribute)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(DimensionAttribute item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public DimensionAttribute Add(string name, string id)
	{
		DimensionAttribute dimensionAttribute = new DimensionAttribute(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)dimensionAttribute);
		return dimensionAttribute;
	}

	public DimensionAttribute Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DimensionAttribute Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, DimensionAttribute item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public DimensionAttribute Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		DimensionAttribute dimensionAttribute = new DimensionAttribute(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)dimensionAttribute);
		return dimensionAttribute;
	}

	public DimensionAttribute Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public DimensionAttribute Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(DimensionAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(DimensionAttribute item, bool cleanUp)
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

	public DimensionAttribute Move(int fromIndex, int toIndex)
	{
		return (DimensionAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public DimensionAttribute Move(string id, int toIndex)
	{
		return (DimensionAttribute)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(DimensionAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(DimensionAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(DimensionAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public override bool IsValidName(string name, out string error)
	{
		if (!((NamedComponentCollection)this).IsValidName(name, typeof(DimensionAttribute), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is Dimension dimension))
		{
			return true;
		}
		if (((NamedComponentCollection)dimension.Hierarchies).ContainsName(name))
		{
			error = SR.AttributeNameIsAlreadyUsedByAHierarchy;
			return false;
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		if (!((NamedComponentCollection)this).IsValidID(id, typeof(DimensionAttribute), ref error))
		{
			return false;
		}
		if (!(((ModelComponentCollection)this).Parent is Dimension dimension))
		{
			return true;
		}
		if (dimension.Hierarchies.Contains(id))
		{
			error = SR.AttributeIDIsAlreadyUsedByAHierarchy;
			return false;
		}
		return true;
	}
}
