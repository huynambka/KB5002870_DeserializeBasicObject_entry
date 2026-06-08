using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("33C44057-2AED-4991-B2F3-A3ED6550C67C")]
internal sealed class AssemblyCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Assembly);

	public Assembly this[string id] => (Assembly)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Assembly this[int index] => (Assembly)(object)((ModelComponentCollection)this)[index];

	internal AssemblyCollection(Server parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal AssemblyCollection(Database parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, ref error);
	}

	internal override bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(id, type, ref error);
	}

	internal override string GetSyntacticallyValidName(string namePrefix, Type type, ModelType modelType, int compatibilityLevel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.GetSyntacticallyValidName(namePrefix, type, modelType, compatibilityLevel);
	}

	internal override string GetSyntacticallyValidID(string idPrefix, Type type)
	{
		return Utils.GetSyntacticallyValidID(idPrefix, type);
	}

	public Assembly Find(string id)
	{
		return (Assembly)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Assembly GetByName(string name)
	{
		return (Assembly)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Assembly FindByName(string name)
	{
		return (Assembly)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Assembly item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public ClrAssembly Add(string name, string id)
	{
		ClrAssembly clrAssembly = new ClrAssembly(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)clrAssembly);
		return clrAssembly;
	}

	public ClrAssembly Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public ClrAssembly Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Assembly item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public ClrAssembly Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		ClrAssembly clrAssembly = new ClrAssembly(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)clrAssembly);
		return clrAssembly;
	}

	public ClrAssembly Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public ClrAssembly Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Assembly item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Assembly item, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, cleanUp);
	}

	public void Remove(string id)
	{
		((ModelComponentCollection)this).Remove(id, true);
	}

	public void Remove(string id, bool cleanUp)
	{
		((ModelComponentCollection)this).Remove(id, cleanUp);
	}

	public Assembly Move(int fromIndex, int toIndex)
	{
		return (Assembly)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Assembly Move(string id, int toIndex)
	{
		return (Assembly)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Assembly item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Assembly item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Assembly item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
