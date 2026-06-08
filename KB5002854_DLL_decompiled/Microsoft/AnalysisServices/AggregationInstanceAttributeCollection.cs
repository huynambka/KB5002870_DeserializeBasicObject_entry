using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("F18562C1-AFF5-4c09-B53A-CD360661BA16")]
public sealed class AggregationInstanceAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationInstanceAttribute);

	public AggregationInstanceAttribute this[string attributeId] => (AggregationInstanceAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public AggregationInstanceAttribute this[int index] => (AggregationInstanceAttribute)(object)((ModelComponentCollection)this)[index];

	internal AggregationInstanceAttributeCollection(AggregationInstanceDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationInstanceAttribute Find(string attributeId)
	{
		return (AggregationInstanceAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(AggregationInstanceAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationInstanceAttribute Add(string attributeId)
	{
		AggregationInstanceAttribute aggregationInstanceAttribute = new AggregationInstanceAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationInstanceAttribute);
		return aggregationInstanceAttribute;
	}

	public void Insert(int index, AggregationInstanceAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationInstanceAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationInstanceAttribute aggregationInstanceAttribute = new AggregationInstanceAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationInstanceAttribute);
		return aggregationInstanceAttribute;
	}

	public void Remove(AggregationInstanceAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationInstanceAttribute item, bool cleanUp)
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

	public AggregationInstanceAttribute Move(int fromIndex, int toIndex)
	{
		return (AggregationInstanceAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationInstanceAttribute Move(string attributeId, int toIndex)
	{
		return (AggregationInstanceAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(AggregationInstanceAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationInstanceAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(AggregationInstanceAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
