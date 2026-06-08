using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("C43BCBCC-4DF3-4b26-88DB-93D058F4315C")]
public sealed class AttributeRelationshipCollection : ModelComponentCollection
{
	protected override Type ItemsType => typeof(AttributeRelationship);

	public AttributeRelationship this[string attributeId] => (AttributeRelationship)(object)((ModelComponentCollection)this).GetItem(attributeId, true, "AttributeID");

	public AttributeRelationship this[int index] => (AttributeRelationship)(object)((ModelComponentCollection)this)[index];

	internal AttributeRelationshipCollection(DimensionAttribute parent)
		: base((IModelComponent)(object)parent)
	{
	}

	public AttributeRelationship Find(string attributeId)
	{
		return (AttributeRelationship)(object)((ModelComponentCollection)this).GetItem(attributeId, false, (string)null);
	}

	public int Add(AttributeRelationship item)
	{
		return ((ModelComponentCollection)this).Add((ModelComponent)(object)item);
	}

	public AttributeRelationship Add(string attributeId)
	{
		AttributeRelationship attributeRelationship = new AttributeRelationship(attributeId);
		((ModelComponentCollection)this).Add((ModelComponent)(object)attributeRelationship);
		return attributeRelationship;
	}

	public void Insert(int index, AttributeRelationship item)
	{
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public AttributeRelationship Insert(int index, string attributeId)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		AttributeRelationship attributeRelationship = new AttributeRelationship(attributeId);
		((ModelComponentCollection)this).Insert(index, (ModelComponent)(object)attributeRelationship);
		return attributeRelationship;
	}

	public void Remove(AttributeRelationship item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(AttributeRelationship item, bool cleanUp)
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

	public AttributeRelationship Move(int fromIndex, int toIndex)
	{
		return (AttributeRelationship)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public AttributeRelationship Move(string attributeId, int toIndex)
	{
		return (AttributeRelationship)(object)((ModelComponentCollection)this).Move(attributeId, toIndex);
	}

	public void Move(AttributeRelationship item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(AttributeRelationship item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string attributeId)
	{
		return ((ModelComponentCollection)this).Contains(attributeId);
	}

	public int IndexOf(AttributeRelationship item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string attributeId)
	{
		return ((ModelComponentCollection)this).IndexOf(attributeId);
	}

	public bool IsValidName(string name)
	{
		string error;
		return IsValidName(name, out error);
	}

	public bool IsValidName(string name, out string error)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IModelComponent parent = ((ModelComponentCollection)this).Parent;
		ModelType modelType = ((ModelComponent)((parent is ModelComponent) ? parent : null)).GetModelType();
		IModelComponent parent2 = ((ModelComponentCollection)this).Parent;
		int compatibilityLevel = ((ModelComponent)((parent2 is ModelComponent) ? parent2 : null)).GetCompatibilityLevel();
		if (!Utils.IsSyntacticallyValidName(name, typeof(AttributeRelationship), modelType, compatibilityLevel, out error))
		{
			return false;
		}
		if (ContainsName(name))
		{
			error = SR.Collections_NameIsNotUnique(name, typeof(AttributeRelationship).Name);
			return false;
		}
		return true;
	}

	public string GetNewName(string namePrefix)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		IModelComponent parent = ((ModelComponentCollection)this).Parent;
		ModelType modelType = ((ModelComponent)((parent is ModelComponent) ? parent : null)).GetModelType();
		IModelComponent parent2 = ((ModelComponentCollection)this).Parent;
		int compatibilityLevel = ((ModelComponent)((parent2 is ModelComponent) ? parent2 : null)).GetCompatibilityLevel();
		namePrefix = ((namePrefix == null) ? SR.AttributeRelationship : Utils.GetSyntacticallyValidName(namePrefix, typeof(AttributeRelationship), modelType, compatibilityLevel));
		if (ContainsName(namePrefix))
		{
			StringGenerator val = new StringGenerator(namePrefix, 100);
			for (string next = val.Next; next != null; next = val.Next)
			{
				if (!ContainsName(next))
				{
					return next;
				}
			}
			throw new Exception();
		}
		return namePrefix;
	}

	public bool ContainsName(string name)
	{
		return IndexOfName(name) != -1;
	}

	public int IndexOfName(string name)
	{
		if (name == null)
		{
			return -1;
		}
		int i = 0;
		for (int count = ((ModelComponentCollection)this).Count; i < count; i++)
		{
			string name2 = this[i].Name;
			if (string.Compare(name, name2, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return i;
			}
			if (string.Compare(name, name2, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
			{
				return i;
			}
		}
		return -1;
	}
}
