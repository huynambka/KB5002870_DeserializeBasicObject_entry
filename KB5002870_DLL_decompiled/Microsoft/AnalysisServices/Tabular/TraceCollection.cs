using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("2E262503-1BE3-4b58-B983-9F9108169D42")]
public sealed class TraceCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Trace);

	public Trace this[string id] => (Trace)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Trace this[int index] => (Trace)(object)((ModelComponentCollection)this)[index];

	internal TraceCollection(Server parent)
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

	public Trace Find(string id)
	{
		return (Trace)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Trace GetByName(string name)
	{
		return (Trace)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Trace FindByName(string name)
	{
		return (Trace)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Trace item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Trace Add(string name, string id)
	{
		Trace trace = new Trace(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)trace);
		return trace;
	}

	public Trace Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Trace Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Trace item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Trace Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Trace trace = new Trace(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)trace);
		return trace;
	}

	public Trace Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Trace Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Trace item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Trace item, bool cleanUp)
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

	public Trace Move(int fromIndex, int toIndex)
	{
		return (Trace)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Trace Move(string id, int toIndex)
	{
		return (Trace)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Trace item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Trace item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Trace item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
