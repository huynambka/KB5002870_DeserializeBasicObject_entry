using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("4CE8C8E9-D1CA-4286-B480-FC39CA60085D")]
public sealed class CalculationPropertyCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(CalculationProperty);

	public CalculationProperty this[string calculationReference] => (CalculationProperty)(object)((ModelComponentCollection)this).GetItem(calculationReference, true, "CalculationReference");

	public CalculationProperty this[int index] => (CalculationProperty)(object)((ModelComponentCollection)this)[index];

	internal CalculationPropertyCollection(MdxScript parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public CalculationProperty Find(string calculationReference)
	{
		return (CalculationProperty)(object)((ModelComponentCollection)this).GetItem(calculationReference, false, (string)null);
	}

	public int Add(CalculationProperty item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public CalculationProperty Add(string calculationReference)
	{
		CalculationProperty calculationProperty = new CalculationProperty(calculationReference);
		((ModelComponentCollection)this).Add((ModelComponent)(object)calculationProperty);
		return calculationProperty;
	}

	public void Insert(int index, CalculationProperty item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CalculationProperty Insert(int index, string calculationReference)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CalculationProperty calculationProperty = new CalculationProperty(calculationReference);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)calculationProperty);
		return calculationProperty;
	}

	public void Remove(CalculationProperty item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CalculationProperty item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string calculationReference)
	{
		((ModelComponentCollection)this).Remove(calculationReference, true);
	}

	public void Remove(string calculationReference, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(calculationReference, cleanUp);
	}

	public CalculationProperty Move(int fromIndex, int toIndex)
	{
		return (CalculationProperty)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CalculationProperty Move(string calculationReference, int toIndex)
	{
		return (CalculationProperty)(object)((ModelComponentCollection)this).Move(calculationReference, toIndex);
	}

	public void Move(CalculationProperty item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CalculationProperty item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string calculationReference)
	{
		return ((ModelComponentCollection)this).Contains(calculationReference);
	}

	public int IndexOf(CalculationProperty item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string calculationReference)
	{
		return ((ModelComponentCollection)this).IndexOf(calculationReference);
	}
}
