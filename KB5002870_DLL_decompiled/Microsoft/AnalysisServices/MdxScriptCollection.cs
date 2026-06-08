using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("EE8DAD06-3F96-4354-AF80-FDBEB3162685")]
public sealed class MdxScriptCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(MdxScript);

	public MdxScript this[string id] => (MdxScript)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public MdxScript this[int index] => (MdxScript)(object)((ModelComponentCollection)this)[index];

	internal MdxScriptCollection(Cube parent)
		: base((IModelComponent)(object)parent)
	{
	}

	internal override bool IsSyntacticallyValidName(string name, Type type, ModelType modelType, int compatibilityLevel, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsSyntacticallyValidName(name, type, modelType, compatibilityLevel, out error);
	}

	internal override bool IsSyntacticallyValidID(string id, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(id, type, out error);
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

	public MdxScript Find(string id)
	{
		return (MdxScript)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public MdxScript GetByName(string name)
	{
		return (MdxScript)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public MdxScript FindByName(string name)
	{
		return (MdxScript)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(MdxScript item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public MdxScript Add(string name, string id)
	{
		MdxScript mdxScript = new MdxScript(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)mdxScript);
		return mdxScript;
	}

	public MdxScript Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MdxScript Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, MdxScript item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public MdxScript Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		MdxScript mdxScript = new MdxScript(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)mdxScript);
		return mdxScript;
	}

	public MdxScript Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public MdxScript Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(MdxScript item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(MdxScript item, bool cleanUp)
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

	public MdxScript Move(int fromIndex, int toIndex)
	{
		return (MdxScript)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public MdxScript Move(string id, int toIndex)
	{
		return (MdxScript)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(MdxScript item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(MdxScript item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(MdxScript item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}
}
