using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("F07A33AC-FADB-4c93-9E25-584923C1C378")]
public sealed class MeasureCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Measure);

	public Measure this[string id] => (Measure)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Measure this[int index] => (Measure)(object)((ModelComponentCollection)this)[index];

	internal MeasureCollection(MeasureGroup parent)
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

	public Measure Find(string id)
	{
		return (Measure)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Measure GetByName(string name)
	{
		return (Measure)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Measure FindByName(string name)
	{
		return (Measure)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Measure item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Measure Add(string name, string id)
	{
		Measure measure = new Measure(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)measure);
		return measure;
	}

	public Measure Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Measure Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Measure item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Measure Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Measure measure = new Measure(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)measure);
		return measure;
	}

	public Measure Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Measure Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Measure item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Measure item, bool cleanUp)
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

	public Measure Move(int fromIndex, int toIndex)
	{
		return (Measure)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Measure Move(string id, int toIndex)
	{
		return (Measure)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Measure item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Measure item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Measure item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public override bool IsValidName(string name, out string error)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (!((NamedComponentCollection)this).IsValidName(name, ref error))
		{
			return false;
		}
		MeasureGroup measureGroup = (MeasureGroup)(object)((ModelComponentCollection)this).Parent;
		if (measureGroup == null)
		{
			return true;
		}
		Cube parentOrNull = measureGroup.ParentOrNull;
		if (parentOrNull == null)
		{
			return true;
		}
		bool flag = (int)((MajorObject)measureGroup).InternalState == 0;
		foreach (MeasureGroup item in (ModelComponentCollection)parentOrNull.MeasureGroups)
		{
			if (measureGroup != item && (flag || ((MajorObject)item).IsLoaded) && ((NamedComponentCollection)item.Measures).ContainsName(name))
			{
				error = SR.Measure_NameShouldBeUniqueInCube;
				return false;
			}
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (!((NamedComponentCollection)this).IsValidID(id, ref error))
		{
			return false;
		}
		MeasureGroup measureGroup = (MeasureGroup)(object)((ModelComponentCollection)this).Parent;
		if (measureGroup == null)
		{
			return true;
		}
		Cube parentOrNull = measureGroup.ParentOrNull;
		if (parentOrNull == null)
		{
			return true;
		}
		bool flag = (int)((MajorObject)measureGroup).InternalState == 0;
		foreach (MeasureGroup item in (ModelComponentCollection)parentOrNull.MeasureGroups)
		{
			if (measureGroup != item && (flag || ((MajorObject)item).IsLoaded) && item.Measures.Contains(id))
			{
				error = SR.Measure_IDShouldBeUniqueInCube;
				return false;
			}
		}
		return true;
	}
}
