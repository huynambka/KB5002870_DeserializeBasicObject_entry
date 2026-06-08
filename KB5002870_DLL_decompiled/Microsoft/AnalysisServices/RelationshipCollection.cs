using System;

namespace Microsoft.AnalysisServices;

public sealed class RelationshipCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(Relationship);

	public Relationship this[string id] => (Relationship)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Relationship this[int index] => (Relationship)(object)((ModelComponentCollection)this)[index];

	internal RelationshipCollection(Dimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public Relationship Find(string id)
	{
		return (Relationship)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public int Add(Relationship item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public Relationship Add(string id)
	{
		Relationship relationship = new Relationship(id);
		((ModelComponentCollection)this).Add((ModelComponent)(object)relationship);
		return relationship;
	}

	public void Insert(int index, Relationship item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Relationship Insert(int index, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Relationship relationship = new Relationship(id);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)relationship);
		return relationship;
	}

	public void Remove(Relationship item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Relationship item, bool cleanUp)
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

	public Relationship Move(int fromIndex, int toIndex)
	{
		return (Relationship)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Relationship Move(string id, int toIndex)
	{
		return (Relationship)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Relationship item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Relationship item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((ModelComponentCollection)this).Contains(id);
	}

	public int IndexOf(Relationship item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((ModelComponentCollection)this).IndexOf(id);
	}
}
