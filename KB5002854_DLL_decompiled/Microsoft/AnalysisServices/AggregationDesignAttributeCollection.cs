using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("0B45CD07-A446-44bd-A8D9-7EE614B944BE")]
public sealed class AggregationDesignAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AggregationDesignAttribute);

	public AggregationDesignAttribute this[string attributeId] => (AggregationDesignAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public AggregationDesignAttribute this[int index] => (AggregationDesignAttribute)(object)((ModelComponentCollection)this)[index];

	internal AggregationDesignAttributeCollection(AggregationDesignDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AggregationDesignAttribute Find(string attributeId)
	{
		return (AggregationDesignAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(AggregationDesignAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AggregationDesignAttribute Add(string attributeId)
	{
		AggregationDesignAttribute aggregationDesignAttribute = new AggregationDesignAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)aggregationDesignAttribute);
		return aggregationDesignAttribute;
	}

	public void Insert(int index, AggregationDesignAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AggregationDesignAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AggregationDesignAttribute aggregationDesignAttribute = new AggregationDesignAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)aggregationDesignAttribute);
		return aggregationDesignAttribute;
	}

	public void Remove(AggregationDesignAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AggregationDesignAttribute item, bool cleanUp)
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

	public AggregationDesignAttribute Move(int fromIndex, int toIndex)
	{
		return (AggregationDesignAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AggregationDesignAttribute Move(string attributeId, int toIndex)
	{
		return (AggregationDesignAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(AggregationDesignAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AggregationDesignAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(AggregationDesignAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
