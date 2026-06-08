using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("3517FE9E-6FB8-47f2-ADB3-AAE9F15D865B")]
public sealed class AttributePermissionCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AttributePermission);

	public AttributePermission this[string attributeId] => (AttributePermission)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public AttributePermission this[int index] => (AttributePermission)(object)((ModelComponentCollection)this)[index];

	internal AttributePermissionCollection(DimensionPermission parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal AttributePermissionCollection(CubeDimensionPermission parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AttributePermission Find(string attributeId)
	{
		return (AttributePermission)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(AttributePermission item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AttributePermission Add(string attributeId)
	{
		AttributePermission attributePermission = new AttributePermission(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)attributePermission);
		return attributePermission;
	}

	public void Insert(int index, AttributePermission item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AttributePermission Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AttributePermission attributePermission = new AttributePermission(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)attributePermission);
		return attributePermission;
	}

	public void Remove(AttributePermission item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AttributePermission item, bool cleanUp)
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

	public AttributePermission Move(int fromIndex, int toIndex)
	{
		return (AttributePermission)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AttributePermission Move(string attributeId, int toIndex)
	{
		return (AttributePermission)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(AttributePermission item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AttributePermission item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(AttributePermission item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
