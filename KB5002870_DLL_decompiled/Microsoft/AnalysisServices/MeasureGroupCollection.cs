using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("2F33828E-52D6-4384-84EC-91C17E0DDCA4")]
public sealed class MeasureGroupCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MeasureGroup);

	public MeasureGroup this[string id] => (MeasureGroup)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MeasureGroup this[int index] => (MeasureGroup)(object)((ModelComponentCollection)this)[index];

	internal MeasureGroupCollection(Cube parent)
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

	public MeasureGroup Find(string id)
	{
		return (MeasureGroup)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MeasureGroup GetByName(string name)
	{
		return (MeasureGroup)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MeasureGroup FindByName(string name)
	{
		return (MeasureGroup)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MeasureGroup item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MeasureGroup Add(string name, string id)
	{
		MeasureGroup measureGroup = new MeasureGroup(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)measureGroup);
		return measureGroup;
	}

	public MeasureGroup Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MeasureGroup Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MeasureGroup item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MeasureGroup Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MeasureGroup measureGroup = new MeasureGroup(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)measureGroup);
		return measureGroup;
	}

	public MeasureGroup Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MeasureGroup Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MeasureGroup item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MeasureGroup item, bool cleanUp)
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

	public MeasureGroup Move(int fromIndex, int toIndex)
	{
		return (MeasureGroup)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MeasureGroup Move(string id, int toIndex)
	{
		return (MeasureGroup)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MeasureGroup item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MeasureGroup item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MeasureGroup item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public override bool CanAdd(ModelComponent item, out string error)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if (!((NamedComponentCollection)this).CanAdd(item, ref error))
		{
			return false;
		}
		if (!(item is MeasureGroup measureGroup))
		{
			error = SR.Collections_AddingObjectOfInvalidType(((object)item).GetType().Name);
			return false;
		}
		if (!((MajorObject)measureGroup).IsLoaded)
		{
			return true;
		}
		Cube cube = (Cube)(object)((ModelComponentCollection)this).Parent;
		if (cube == null)
		{
			return true;
		}
		bool flag = (int)((MajorObject)cube).InternalState == 0;
		MeasureCollection measureCollection = null;
		foreach (MeasureGroup item2 in (ModelComponentCollection)cube.MeasureGroups)
		{
			if (flag || ((MajorObject)item2).IsLoaded)
			{
				measureCollection = item2.Measures;
				break;
			}
		}
		if (measureCollection == null)
		{
			return true;
		}
		foreach (Measure item3 in (ModelComponentCollection)measureGroup.Measures)
		{
			if (!((NamedComponentCollection)measureCollection).IsValidID(((NamedComponent)item3).ID, ref error))
			{
				return false;
			}
			if (!((NamedComponentCollection)measureCollection).IsValidName(((NamedComponent)item3).Name, ref error))
			{
				return false;
			}
		}
		return true;
	}
}
