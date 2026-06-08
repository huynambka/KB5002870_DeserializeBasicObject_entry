using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("77865125-F4A2-43ac-B6B7-59BE25D62C4E")]
public sealed class CubeDimensionCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(CubeDimension);

	public CubeDimension this[string id] => (CubeDimension)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public CubeDimension this[int index] => (CubeDimension)(object)((ModelComponentCollection)this)[index];

	internal CubeDimensionCollection(Cube parent)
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

	public CubeDimension Find(string id)
	{
		return (CubeDimension)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public void Remove(CubeDimension item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CubeDimension item, bool cleanUp)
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

	public CubeDimension Move(int fromIndex, int toIndex)
	{
		return (CubeDimension)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CubeDimension Move(string id, int toIndex)
	{
		return (CubeDimension)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(CubeDimension item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CubeDimension item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(CubeDimension item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public CubeDimension GetByName(string name)
	{
		return (CubeDimension)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public CubeDimension FindByName(string name)
	{
		return (CubeDimension)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(CubeDimension item)
	{
		int count = ((ModelComponentCollection)this).Count;
		Insert(count, item);
		return count;
	}

	public CubeDimension Add(string dimensionId)
	{
		return Insert(((ModelComponentCollection)this).Count, dimensionId);
	}

	public CubeDimension Add(string dimensionId, string name, string id)
	{
		return Insert(((ModelComponentCollection)this).Count, dimensionId, name, id);
	}

	public void Insert(int index, CubeDimension item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (((NamedComponent)item).ID == null || ((NamedComponent)item).Name == null)
		{
			Cube cube = (Cube)(object)((ModelComponentCollection)this).Parent;
			if (cube == null)
			{
				throw new InvalidOperationException();
			}
			Database parent = cube.Parent;
			if (parent == null)
			{
				throw new InvalidOperationException(SR.Parent_DirectOrIndirectIsMissing(((ModelComponent)cube).FriendlyName, typeof(Database).Name));
			}
			Dimension dimension = parent.Dimensions[item.DimensionID];
			if (((NamedComponent)item).ID == null)
			{
				((NamedComponent)item).ID = ((NamedComponent)dimension).ID;
			}
			if (((NamedComponent)item).Name == null)
			{
				((NamedComponent)item).Name = ((NamedComponent)dimension).Name;
			}
		}
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CubeDimension Insert(int index, string dimensionId)
	{
		Cube cube = (Cube)(object)((ModelComponentCollection)this).Parent;
		if (cube == null)
		{
			throw new InvalidOperationException();
		}
		Database parent = cube.Parent;
		if (parent == null)
		{
			throw new InvalidOperationException(SR.Parent_DirectOrIndirectIsMissing(((ModelComponent)cube).FriendlyName, typeof(Database).Name));
		}
		Dimension dimension = parent.Dimensions[dimensionId];
		CubeDimension cubeDimension = Add(dimensionId, ((NamedComponentCollection)this).GetNewName(((NamedComponent)dimension).Name), ((NamedComponentCollection)this).GetNewID(((NamedComponent)dimension).ID));
		if (((ModelComponentCollection)dimension.Translations).Count > 0 && ((ModelComponentCollection)cubeDimension.Translations).Count == 0)
		{
			((ModelComponentCollection)dimension.Translations).CopyTo((ModelComponentCollection)(object)cubeDimension.Translations);
		}
		return cubeDimension;
	}

	public CubeDimension Insert(int index, string dimensionId, string name, string id)
	{
		CubeDimension cubeDimension = new CubeDimension(dimensionId, name, id);
		Insert(index, cubeDimension);
		return cubeDimension;
	}
}
