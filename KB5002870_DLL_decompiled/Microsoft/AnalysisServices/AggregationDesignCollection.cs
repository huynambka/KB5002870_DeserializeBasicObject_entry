using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("DE776BB8-AD5A-40bf-91A4-D3A440AC0462")]
public sealed class AggregationDesignCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(AggregationDesign);

	public AggregationDesign this[string id] => (AggregationDesign)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public AggregationDesign this[int index] => (AggregationDesign)(object)((ModelComponentCollection)this)[index];

	protected override bool Preloadable => true;

	internal AggregationDesignCollection(MeasureGroup parent)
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

	public AggregationDesign Find(string id)
	{
		return (AggregationDesign)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public AggregationDesign GetByName(string name)
	{
		return (AggregationDesign)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public AggregationDesign FindByName(string name)
	{
		return (AggregationDesign)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(AggregationDesign item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationDesign Add(string name, string id)
	{
		AggregationDesign aggregationDesign = new AggregationDesign(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)aggregationDesign);
		return aggregationDesign;
	}

	public AggregationDesign Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public AggregationDesign Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, AggregationDesign item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationDesign Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationDesign aggregationDesign = new AggregationDesign(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)aggregationDesign);
		return aggregationDesign;
	}

	public AggregationDesign Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public AggregationDesign Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(AggregationDesign item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationDesign item, bool cleanUp)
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

	public AggregationDesign Move(int fromIndex, int toIndex)
	{
		return (AggregationDesign)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationDesign Move(string id, int toIndex)
	{
		return (AggregationDesign)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(AggregationDesign item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationDesign item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(AggregationDesign item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
