using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public class DatabaseCollection : IList<Database>, ICollection<Database>, IEnumerable<Database>, IEnumerable
{
	private List<Database> list = new List<Database>();

	private Dictionary<string, Database> mapById = new Dictionary<string, Database>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, Database> mapByName = new Dictionary<string, Database>(StringComparer.InvariantCultureIgnoreCase);

	public Server Server { get; private set; }

	public Database this[string name]
	{
		get
		{
			Database database = FindByName(name);
			if (database == null)
			{
				throw new InvalidOperationException($"Database with name '{name}' does not exist");
			}
			return database;
		}
	}

	public Database this[int index]
	{
		get
		{
			return list[index];
		}
		set
		{
			RemoveAt(index);
			Insert(index, value);
		}
	}

	public int Count => list.Count;

	public bool IsReadOnly => false;

	internal DatabaseCollection(Server server)
		: this(server, null)
	{
	}

	internal DatabaseCollection(Server server, IEnumerable<Database> databases)
	{
		Server = server;
		if (databases == null)
		{
			return;
		}
		list.AddRange(databases);
		foreach (Database database in databases)
		{
			AddToMaps(database);
		}
	}

	public Database FindById(string id)
	{
		if (mapById.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public Database FindByName(string name)
	{
		if (mapByName.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	private void CheckAdd(Database db)
	{
		if (db.Server != null)
		{
			throw new InvalidOperationException($"Database '{db.Name}' already belongs to a server");
		}
		if (db.IsDeleted)
		{
			throw new InvalidOperationException($"Database '{db.Name}' has been deleted and cannot be used anymore");
		}
		if (string.IsNullOrEmpty(db.ID) || string.IsNullOrEmpty(db.Name))
		{
			throw new InvalidOperationException("Database ID and name cannot be empty");
		}
		if (FindById(db.ID) != null)
		{
			throw new InvalidOperationException($"Database with ID '{db.ID}' already exists");
		}
		if (FindByName(db.Name) != null)
		{
			throw new InvalidOperationException($"Database with name '{db.Name}' already exists");
		}
	}

	private void OnAdd(Database db)
	{
		AddToMaps(db);
		db.Server = Server;
	}

	internal void OnRename(Database db, string newDbName)
	{
		Database database = FindByName(newDbName);
		if (database != null && database != db)
		{
			throw new InvalidOperationException($"Database with name '{newDbName}' already exists");
		}
		mapByName.Add(newDbName, db);
		mapByName.Remove(db.Name);
	}

	private void CheckDelete(Database db)
	{
		if (!list.Contains(db))
		{
			throw new InvalidOperationException($"Database '{db.Name}' does not exist");
		}
	}

	private void AddToMaps(Database db)
	{
		mapById.Add(db.ID, db);
		mapByName.Add(db.Name, db);
	}

	private void RemoveFromMaps(Database db)
	{
		mapById.Remove(db.ID);
		mapByName.Remove(db.Name);
	}

	public int IndexOf(Database db)
	{
		return list.IndexOf(db);
	}

	public void Insert(int index, Database db)
	{
		CheckAdd(db);
		list.Insert(index, db);
		OnAdd(db);
	}

	public void RemoveAt(int index)
	{
		Database db = this[index];
		CheckDelete(db);
		list.RemoveAt(index);
		RemoveFromMaps(db);
		Server.OnDatabaseDelete(db);
	}

	public void Add(Database db)
	{
		CheckAdd(db);
		list.Add(db);
		OnAdd(db);
	}

	public void Clear()
	{
		List<Database> list = this.list;
		this.list = new List<Database>();
		mapById.Clear();
		mapByName.Clear();
		foreach (Database item in list)
		{
			Server.OnDatabaseDelete(item);
		}
	}

	public bool Contains(Database db)
	{
		return list.Contains(db);
	}

	public void CopyTo(Database[] array, int arrayIndex)
	{
		list.CopyTo(array, arrayIndex);
	}

	public bool Remove(Database db)
	{
		int num = list.IndexOf(db);
		if (num < 0)
		{
			return false;
		}
		RemoveAt(num);
		return true;
	}

	public IEnumerator<Database> GetEnumerator()
	{
		return list.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return list.GetEnumerator();
	}
}
