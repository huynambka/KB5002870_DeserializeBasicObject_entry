using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("417A2A43-AFEE-40ee-BCE5-88B703120A54")]
public sealed class PerspectiveCollection : MajorObjectCollection
{
	protected override Type ItemsType => typeof(Perspective);

	public Perspective this[string id] => (Perspective)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Perspective this[int index] => (Perspective)(object)((ModelComponentCollection)this)[index];

	internal PerspectiveCollection(Cube parent)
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

	public Perspective Find(string id)
	{
		return (Perspective)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Perspective GetByName(string name)
	{
		return (Perspective)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Perspective FindByName(string name)
	{
		return (Perspective)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Perspective item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Perspective Add(string name, string id)
	{
		Perspective perspective = new Perspective(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)perspective);
		return perspective;
	}

	public Perspective Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Perspective Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Perspective item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Perspective Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Perspective perspective = new Perspective(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)perspective);
		return perspective;
	}

	public Perspective Insert(int index, string name)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Perspective Insert(int index)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Perspective item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Perspective item, bool cleanUp)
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

	public Perspective Move(int fromIndex, int toIndex)
	{
		return (Perspective)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Perspective Move(string id, int toIndex)
	{
		return (Perspective)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Perspective item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Perspective item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Perspective item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	public override bool IsValidName(string name, out string error)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		name = Utils.Trim(name);
		if (!((NamedComponentCollection)this).IsValidName(name, typeof(Perspective), ref error))
		{
			return false;
		}
		Cube cube = (Cube)(object)((ModelComponentCollection)this).Parent;
		if (cube == null)
		{
			return true;
		}
		if (string.Compare(name, ((NamedComponent)cube).Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			error = SR.PerspectiveNameIsAlreadyUsedByACube(name);
			return false;
		}
		bool flag = (int)((MajorObject)cube).InternalState == 0;
		Database parent = cube.Parent;
		if (parent == null)
		{
			return true;
		}
		foreach (Cube item in (ModelComponentCollection)parent.Cubes)
		{
			if (item != cube)
			{
				if (string.Compare(name, ((NamedComponent)item).Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					error = SR.PerspectiveNameIsAlreadyUsedByACube(name);
					return false;
				}
				if ((flag || ((MajorObject)item).IsLoaded) && ((NamedComponentCollection)item.Perspectives).ContainsName(name))
				{
					error = SR.PerspectiveNameIsAlreadyUsedInAnotherCube(((NamedComponent)item).Name, name);
					return false;
				}
			}
		}
		return true;
	}

	public override bool IsValidID(string id, out string error)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		id = Utils.Trim(id);
		if (!((NamedComponentCollection)this).IsValidID(id, typeof(Perspective), ref error))
		{
			return false;
		}
		Cube cube = (Cube)(object)((ModelComponentCollection)this).Parent;
		if (cube == null)
		{
			return true;
		}
		if (string.Compare(id, ((NamedComponent)cube).ID, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
		{
			error = SR.PerspectiveIDIsAlreadyUsedByACube(id);
			return false;
		}
		bool flag = (int)((MajorObject)cube).InternalState == 0;
		Database parent = cube.Parent;
		if (parent == null)
		{
			return true;
		}
		foreach (Cube item in (ModelComponentCollection)parent.Cubes)
		{
			if (item != cube)
			{
				if (string.Compare(id, ((NamedComponent)item).ID, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					error = SR.PerspectiveIDIsAlreadyUsedByACube(id);
					return false;
				}
				if ((flag || ((MajorObject)item).IsLoaded) && item.Perspectives.Contains(id))
				{
					error = SR.PerspectiveIDIsAlreadyUsedInAnotherCube(((NamedComponent)item).Name, id);
					return false;
				}
			}
		}
		return true;
	}
}
