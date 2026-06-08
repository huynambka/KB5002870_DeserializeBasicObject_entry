using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("5D7B553C-E189-419e-888B-A803060363C7")]
public sealed class PerspectiveAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(PerspectiveAttribute);

	public PerspectiveAttribute this[string attributeId] => (PerspectiveAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public PerspectiveAttribute this[int index] => (PerspectiveAttribute)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveAttributeCollection(PerspectiveDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public PerspectiveAttribute Find(string attributeId)
	{
		return (PerspectiveAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(PerspectiveAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public PerspectiveAttribute Add(string attributeId)
	{
		PerspectiveAttribute perspectiveAttribute = new PerspectiveAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)perspectiveAttribute);
		return perspectiveAttribute;
	}

	public void Insert(int index, PerspectiveAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public PerspectiveAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		PerspectiveAttribute perspectiveAttribute = new PerspectiveAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)perspectiveAttribute);
		return perspectiveAttribute;
	}

	public void Remove(PerspectiveAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(PerspectiveAttribute item, bool cleanUp)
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

	public PerspectiveAttribute Move(int fromIndex, int toIndex)
	{
		return (PerspectiveAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public PerspectiveAttribute Move(string attributeId, int toIndex)
	{
		return (PerspectiveAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(PerspectiveAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(PerspectiveAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(PerspectiveAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
