using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("7AFAFBB0-E563-40ea-85CF-BF2B01272ABA")]
public sealed class CubeAttributeCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(CubeAttribute);

	public CubeAttribute this[string attributeId] => (CubeAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public CubeAttribute this[int index] => (CubeAttribute)(object)((ModelComponentCollection)this)[index];

	internal CubeAttributeCollection(CubeDimension parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public CubeAttribute Find(string attributeId)
	{
		return (CubeAttribute)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(CubeAttribute item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public CubeAttribute Add(string attributeId)
	{
		CubeAttribute cubeAttribute = new CubeAttribute(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)cubeAttribute);
		return cubeAttribute;
	}

	public void Insert(int index, CubeAttribute item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public CubeAttribute Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		CubeAttribute cubeAttribute = new CubeAttribute(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)cubeAttribute);
		return cubeAttribute;
	}

	public void Remove(CubeAttribute item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(CubeAttribute item, bool cleanUp)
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

	public CubeAttribute Move(int fromIndex, int toIndex)
	{
		return (CubeAttribute)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public CubeAttribute Move(string attributeId, int toIndex)
	{
		return (CubeAttribute)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(CubeAttribute item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(CubeAttribute item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(CubeAttribute item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}
}
