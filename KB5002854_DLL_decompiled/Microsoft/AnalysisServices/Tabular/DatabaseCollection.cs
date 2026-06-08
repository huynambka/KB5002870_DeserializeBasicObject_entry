using System;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("F4C66028-67C0-4a43-9169-1D53381162D6")]
public sealed class DatabaseCollection : MajorObjectCollection
{
	private Server server;

	protected override Type ItemsType => typeof(Database);

	public Database this[string id] => (Database)(object)((ModelComponentCollection)this).GetItem(id, true, "ID");

	public Database this[int index] => (Database)(object)((ModelComponentCollection)this)[index];

	internal DatabaseCollection(Server parent)
		: base((IModelComponent)(object)parent)
	{
		server = parent;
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

	public Database GetByName(string name)
	{
		return (Database)(object)((NamedComponentCollection)this).BaseGetByName(name, true);
	}

	public Database Find(string id)
	{
		return (Database)(object)((ModelComponentCollection)this).GetItem(id, false, (string)null);
	}

	public Database FindByName(string name)
	{
		return (Database)(object)((NamedComponentCollection)this).BaseGetByName(name, false);
	}

	public int Add(Database item)
	{
		return ((MajorObjectCollection)this).Add((ModelComponent)(object)item);
	}

	public Database Add(string name, string id)
	{
		Database database = new Database(name, id);
		((MajorObjectCollection)this).Add((ModelComponent)(object)database);
		InitializeNewDatabase(database);
		return database;
	}

	public Database Add(string name)
	{
		return Add(name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Database Add()
	{
		return Add(((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Insert(int index, Database item)
	{
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)item);
	}

	public Database Insert(int index, string name, string id)
	{
		if (index < 0 || index > ((ModelComponentCollection)this).Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Database database = new Database(name, id);
		((MajorObjectCollection)this).Insert(index, (ModelComponent)(object)database);
		InitializeNewDatabase(database);
		return database;
	}

	public Database Insert(int index, string name)
	{
		return Insert(index, name, ((NamedComponentCollection)this).GetNewID(name));
	}

	public Database Insert(int index)
	{
		return Insert(index, ((NamedComponentCollection)this).GetNewName(), ((NamedComponentCollection)this).GetNewID());
	}

	public void Remove(Database item)
	{
		((ModelComponentCollection)this).Remove((IModelComponent)(object)item, true);
	}

	public void Remove(Database item, bool cleanUp)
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

	public Database Move(int fromIndex, int toIndex)
	{
		return (Database)(object)((ModelComponentCollection)this).Move(fromIndex, toIndex);
	}

	public Database Move(string id, int toIndex)
	{
		return (Database)(object)((ModelComponentCollection)this).Move(id, toIndex);
	}

	public void Move(Database item, int toIndex)
	{
		((ModelComponentCollection)this).Move((IModelComponent)(object)item, toIndex);
	}

	public bool Contains(Database item)
	{
		return ((ModelComponentCollection)this).Contains((IModelComponent)(object)item);
	}

	public bool Contains(string id)
	{
		return ((NamedComponentCollection)this).Contains(id);
	}

	public int IndexOf(Database item)
	{
		return ((ModelComponentCollection)this).IndexOf((IModelComponent)(object)item);
	}

	public int IndexOf(string id)
	{
		return ((NamedComponentCollection)this).IndexOf(id);
	}

	internal override void OnItemAdding(IModelComponent item)
	{
		if (((ModelComponentCollection)this).Parent != null)
		{
			((Server)(object)((ModelComponentCollection)this).Parent).NotifyDatabaseAdding((Database)(object)item);
		}
	}

	internal override void OnItemAdded(IModelComponent item)
	{
		if (((ModelComponentCollection)this).Parent != null)
		{
			((Server)(object)((ModelComponentCollection)this).Parent).NotifyDatabaseAdded((Database)(object)item);
		}
	}

	private void InitializeNewDatabase(Database item)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected I4, but got Unknown
		if (!(((ModelComponentCollection)this).Parent is Server server))
		{
			return;
		}
		if (((Server)server).DefaultCompatibilityLevel > 0)
		{
			((Database)item).CompatibilityLevel = ((Server)server).DefaultCompatibilityLevel;
		}
		if ((int)((Server)server).ServerMode != 3)
		{
			ServerMode serverMode = ((Server)server).ServerMode;
			switch ((int)serverMode)
			{
			case 0:
				((Database)item).StorageEngineUsed = (StorageEngineUsed)0;
				break;
			case 1:
			case 2:
				((Database)item).StorageEngineUsed = (StorageEngineUsed)1;
				break;
			case 3:
				break;
			}
		}
	}
}
