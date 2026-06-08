using System;

namespace Microsoft.AnalysisServices;

public sealed class RelationshipEndAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(RelationshipEndAttribute);

	public RelationshipEndAttribute this[string attributeId] => (RelationshipEndAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public RelationshipEndAttribute this[int index] => (RelationshipEndAttribute)(object)((ModelComponentCollection)this)[index];

	internal RelationshipEndAttributeCollection(RelationshipEnd parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public RelationshipEndAttribute Find(string attributeId)
	{
		return (RelationshipEndAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(RelationshipEndAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public RelationshipEndAttribute Add(string attributeId)
	{
		RelationshipEndAttribute relationshipEndAttribute = new RelationshipEndAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)relationshipEndAttribute);
		return relationshipEndAttribute;
	}

	public void Insert(int index, RelationshipEndAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public RelationshipEndAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		RelationshipEndAttribute relationshipEndAttribute = new RelationshipEndAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)relationshipEndAttribute);
		return relationshipEndAttribute;
	}

	public void Remove(RelationshipEndAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(RelationshipEndAttribute item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string attributeId)
	{
		((ModelComponentCollection)this).Remove(attributeId, true);
	}

	public void Remove(string attributeId, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(attributeId, cleanUp);
	}

	public RelationshipEndAttribute Move(int fromIndex, int toIndex)
	{
		return (RelationshipEndAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public RelationshipEndAttribute Move(string attributeId, int toIndex)
	{
		return (RelationshipEndAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(RelationshipEndAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(RelationshipEndAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(RelationshipEndAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
