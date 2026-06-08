using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("4CF930A2-FED5-48c0-AC50-DD4FBDA3E6A8")]
public abstract class NamedComponentCollection : ModelComponentCollection, INamedComponentCollection, IModelComponentCollection, ICollection, IEnumerable
{
	internal string DefaultNamePrefix => ItemsType.Name;

	internal string DefaultIDPrefix => ItemsType.Name;

	protected NamedComponentCollection(IModelComponent parent)
		: base(parent)
	{
	}

	internal INamedComponent BaseGetByName(string name, bool throwIfNotFound)
	{
		int num = IndexOfName(name);
		if (num == -1)
		{
			if (throwIfNotFound)
			{
				throw Utils.CreateItemNotFoundException(name, "Name", ItemsType.Name);
			}
			return null;
		}
		return (INamedComponent)base[num];
	}

	public int IndexOfName(string name)
	{
		if (name == null)
		{
			return -1;
		}
		int i = 0;
		for (int count = base.Count; i < count; i++)
		{
			string name2 = ((INamedComponent)base[i]).Name;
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

	public new int IndexOf(string id)
	{
		return base.IndexOf(id);
	}

	public override bool CanAdd(ModelComponent item, out string error)
	{
		NamedComponent namedComponent = item as NamedComponent;
		ModelComponent modelComponent = base.Parent as ModelComponent;
		if (item == null)
		{
			error = SR.Collections_CannotAddANullItem;
			return false;
		}
		if (namedComponent == null || !ItemsType.IsAssignableFrom(item.GetType()))
		{
			error = SR.Collections_AddingObjectOfInvalidType(item.GetType().Name);
			return false;
		}
		if (Contains(item))
		{
			error = SR.Collections_ItemAlreadyExists;
			return false;
		}
		if (!IsValidID(namedComponent.ID, out error))
		{
			return false;
		}
		if (!IsValidName(namedComponent.Name, ItemsType, modelComponent.GetModelType(), modelComponent.GetCompatibilityLevel(), out error))
		{
			return false;
		}
		if (!namedComponent.IsCompatible(modelComponent.GetModelType(), modelComponent.GetCompatibilityLevel(), out error))
		{
			return false;
		}
		error = null;
		return true;
	}

	protected internal override int Add(ModelComponent item)
	{
		ValidateForAddOrInsert(item as NamedComponent);
		return base.Add(item);
	}

	private void ValidateForAddOrInsert(NamedComponent obj)
	{
		if (obj == null)
		{
			throw new InvalidOperationException(SR.Collections_CannotAddANullItem);
		}
		if (Contains(obj))
		{
			throw new InvalidOperationException(SR.Collections_ItemIsAlreadyInCollectionException(obj.Name, obj.GetType().Name, GetType().Name));
		}
		if (!IsValidID(obj.ID, out var error))
		{
			throw new InvalidOperationException(error);
		}
		ModelComponent modelComponent = base.Parent as ModelComponent;
		if (!IsValidName(obj.Name, ItemsType, modelComponent.GetModelType(), modelComponent.GetCompatibilityLevel(), out error))
		{
			throw new InvalidOperationException(error);
		}
		if (modelComponent.GetModelType() != ModelType.Default || modelComponent.GetCompatibilityLevel() > 0)
		{
			obj.ValidateCompatibility(modelComponent.GetModelType(), modelComponent.GetCompatibilityLevel());
		}
	}

	protected internal override void Insert(int index, ModelComponent item)
	{
		if (index < 0 || index > base.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		ValidateForAddOrInsert(item as NamedComponent);
		base.Insert(index, item);
	}

	public bool ContainsName(string name)
	{
		return IndexOfName(name) != -1;
	}

	public new bool Contains(string id)
	{
		return base.Contains(id);
	}

	public string GetNewName()
	{
		return GetNewName(DefaultNamePrefix);
	}

	public string GetNewName(string namePrefix)
	{
		ModelType modelType = (base.Parent as ModelComponent).GetModelType();
		int compatibilityLevel = (base.Parent as ModelComponent).GetCompatibilityLevel();
		namePrefix = ((namePrefix == null) ? DefaultNamePrefix : GetSyntacticallyValidName(namePrefix, ItemsType, modelType, compatibilityLevel));
		if (!IsValidName(namePrefix))
		{
			StringGenerator stringGenerator = new StringGenerator(namePrefix, 100);
			for (string next = stringGenerator.Next; next != null; next = stringGenerator.Next)
			{
				if (IsValidName(next))
				{
					return next;
				}
			}
			throw new Exception();
		}
		return namePrefix;
	}

	internal abstract string GetSyntacticallyValidName(string namePrefix, Type type, ModelType modelType, int compatibilityLevel);

	public string GetNewID()
	{
		return GetNewID(DefaultIDPrefix);
	}

	public string GetNewID(string idPrefix)
	{
		idPrefix = ((idPrefix != null) ? GetSyntacticallyValidID(idPrefix, ItemsType) : DefaultIDPrefix);
		if (!IsValidID(idPrefix))
		{
			StringGenerator stringGenerator = new StringGenerator(idPrefix, 100);
			for (string next = stringGenerator.Next; next != null; next = stringGenerator.Next)
			{
				if (IsValidID(next))
				{
					return next;
				}
			}
			throw new Exception();
		}
		return idPrefix;
	}

	internal abstract string GetSyntacticallyValidID(string idPrefix, Type type);

	public bool IsValidName(string name)
	{
		string error;
		return IsValidName(name, out error);
	}

	public virtual bool IsValidName(string name, out string error)
	{
		return IsValidName(name, ItemsType, out error);
	}

	internal bool IsValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		error = null;
		if (!IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error))
		{
			return false;
		}
		if (ContainsName(name))
		{
			error = SR.Collections_NameIsNotUnique(name, ItemsType.Name);
			return false;
		}
		return true;
	}

	internal abstract bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error);

	protected bool IsValidName(string name, Type type, out string error)
	{
		error = null;
		ModelComponent modelComponent = base.Parent as ModelComponent;
		if (!IsValidName(name, type, modelComponent.GetModelType(), modelComponent.GetCompatibilityLevel(), out error))
		{
			return false;
		}
		if (ContainsName(name))
		{
			error = SR.Collections_NameIsNotUnique(name, ItemsType.Name);
			return false;
		}
		return true;
	}

	public bool IsValidID(string id)
	{
		string error;
		return IsValidID(id, out error);
	}

	public virtual bool IsValidID(string id, out string error)
	{
		return IsValidID(id, ItemsType, out error);
	}

	protected bool IsValidID(string id, Type type, out string error)
	{
		if (!IsSyntacticallyValidID(id, type, out error))
		{
			return false;
		}
		if (Contains(id))
		{
			error = SR.Collections_IDIsNotUnique(id, ItemsType.Name);
			return false;
		}
		return true;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal abstract bool IsSyntacticallyValidID(string id, Type type, out string error);
}
