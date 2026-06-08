using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4A78CC70-9330-43e6-8C00-B257E91999C6")]
public sealed class AggregationCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(Aggregation);

	public Aggregation this[string id] => (Aggregation)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Aggregation this[int index] => (Aggregation)(object)((ModelComponentCollection)this)[index];

	internal AggregationCollection(AggregationDesign parent)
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

	public Aggregation Find(string id)
	{
		return (Aggregation)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Aggregation GetByName(string name)
	{
		return (Aggregation)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Aggregation FindByName(string name)
	{
		return (Aggregation)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Aggregation item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Aggregation Add(string name, string id)
	{
		Aggregation aggregation = new Aggregation(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)aggregation);
		return aggregation;
	}

	public Aggregation Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Aggregation Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Aggregation item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Aggregation Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Aggregation aggregation = new Aggregation(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)aggregation);
		return aggregation;
	}

	public Aggregation Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Aggregation Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Aggregation item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Aggregation item, bool cleanUp)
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

	public Aggregation Move(int fromIndex, int toIndex)
	{
		return (Aggregation)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Aggregation Move(string id, int toIndex)
	{
		return (Aggregation)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Aggregation item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Aggregation item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Aggregation item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
