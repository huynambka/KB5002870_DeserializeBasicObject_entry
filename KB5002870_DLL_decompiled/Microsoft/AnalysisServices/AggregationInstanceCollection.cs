using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("3693796F-221D-496f-9A16-79CDE61E9430")]
public sealed class AggregationInstanceCollection : NamedComponentCollection
{
	protected override Type ItemsType => typeof(AggregationInstance);

	public AggregationInstance this[string id] => (AggregationInstance)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public AggregationInstance this[int index] => (AggregationInstance)(object)((ModelComponentCollection)this)[index];

	internal AggregationInstanceCollection(Partition parent)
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

	public AggregationInstance Find(string id)
	{
		return (AggregationInstance)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public AggregationInstance GetByName(string name)
	{
		return (AggregationInstance)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public AggregationInstance FindByName(string name)
	{
		return (AggregationInstance)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(AggregationInstance item)
	{
		return ((NamedComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationInstance Add(string name, string id)
	{
		AggregationInstance aggregationInstance = new AggregationInstance(name, id);
		((NamedComponentCollection)this).Add((ModelComponent)(object)aggregationInstance);
		return aggregationInstance;
	}

	public AggregationInstance Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public AggregationInstance Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, AggregationInstance item)
	{
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationInstance Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationInstance aggregationInstance = new AggregationInstance(name, id);
		((NamedComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationInstance);
		return aggregationInstance;
	}

	public AggregationInstance Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public AggregationInstance Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(AggregationInstance item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationInstance item, bool cleanUp)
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

	public AggregationInstance Move(int fromIndex, int toIndex)
	{
		return (AggregationInstance)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationInstance Move(string id, int toIndex)
	{
		return (AggregationInstance)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(AggregationInstance item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationInstance item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(AggregationInstance item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
