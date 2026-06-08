using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("83FF277E-137B-4667-B6DA-86AFD2E923CE")]
public sealed class AggregationAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationAttribute);

	public AggregationAttribute this[string attributeId] => (AggregationAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public AggregationAttribute this[int index] => (AggregationAttribute)(object)((ModelComponentCollection)this)[index];

	internal AggregationAttributeCollection(AggregationDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationAttribute Find(string attributeId)
	{
		return (AggregationAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(AggregationAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationAttribute Add(string attributeId)
	{
		AggregationAttribute aggregationAttribute = new AggregationAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationAttribute);
		return aggregationAttribute;
	}

	public void Insert(int index, AggregationAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationAttribute aggregationAttribute = new AggregationAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationAttribute);
		return aggregationAttribute;
	}

	public void Remove(AggregationAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationAttribute item, bool cleanUp)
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

	public AggregationAttribute Move(int fromIndex, int toIndex)
	{
		return (AggregationAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationAttribute Move(string attributeId, int toIndex)
	{
		return (AggregationAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(AggregationAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(AggregationAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
