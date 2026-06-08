using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("CA8FC5AC-EFE3-4b62-958A-15C0DF4857AB")]
public sealed class KpiCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Kpi);

	public Kpi this[string id] => (Kpi)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Kpi this[int index] => (Kpi)(object)((ModelComponentCollection)this)[index];

	internal KpiCollection(Cube parent)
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

	public Kpi Find(string id)
	{
		return (Kpi)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Kpi GetByName(string name)
	{
		return (Kpi)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Kpi FindByName(string name)
	{
		return (Kpi)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Kpi item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Kpi Add(string name, string id)
	{
		Kpi kpi = new Kpi(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)kpi);
		return kpi;
	}

	public Kpi Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Kpi Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Kpi item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Kpi Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Kpi kpi = new Kpi(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)kpi);
		return kpi;
	}

	public Kpi Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Kpi Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Kpi item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Kpi item, bool cleanUp)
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

	public Kpi Move(int fromIndex, int toIndex)
	{
		return (Kpi)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Kpi Move(string id, int toIndex)
	{
		return (Kpi)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Kpi item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Kpi item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Kpi item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
