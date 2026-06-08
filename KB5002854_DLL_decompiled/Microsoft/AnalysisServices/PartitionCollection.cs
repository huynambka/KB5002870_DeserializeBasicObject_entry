using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("13FE09CD-B07D-4743-8D30-8FD46761DF9B")]
public sealed class PartitionCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Partition);

	public Partition this[string id] => (Partition)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Partition this[int index] => (Partition)(object)((ModelComponentCollection)this)[index];

	protected override bool Preloadable => true;

	internal PartitionCollection(MeasureGroup parent)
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

	public Partition Find(string id)
	{
		return (Partition)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Partition GetByName(string name)
	{
		return (Partition)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Partition FindByName(string name)
	{
		return (Partition)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Partition item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Partition Add(string name, string id)
	{
		Partition partition = new Partition(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)partition);
		return partition;
	}

	public Partition Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Partition Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Partition item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Partition Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Partition partition = new Partition(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)partition);
		return partition;
	}

	public Partition Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Partition Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Partition item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Partition item, bool cleanUp)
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

	public Partition Move(int fromIndex, int toIndex)
	{
		return (Partition)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Partition Move(string id, int toIndex)
	{
		return (Partition)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Partition item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Partition item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Partition item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
