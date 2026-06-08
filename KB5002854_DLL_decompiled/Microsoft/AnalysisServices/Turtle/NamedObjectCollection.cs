using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class NamedObjectCollection<TParent, TItem> : ObjectCollection<TParent, TItem>, INamedObjectCollection<TItem>, IObjectCollection<TItem>, IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable where TParent : MetadataObject where TItem : MetadataObject, INamedObject
{
	private StringComparer nameComparer = StringComparer.InvariantCultureIgnoreCase;

	private Dictionary<string, TItem> mapByName = new Dictionary<string, TItem>(StringComparer.InvariantCultureIgnoreCase);

	public TItem this[string name] => Get(name);

	public StringComparer NameComparer => nameComparer;

	protected NamedObjectCollection(TParent parent)
		: base(parent)
	{
	}

	protected override void CheckAdd(TItem item)
	{
		base.CheckAdd(item);
		if (!Server.DisableValidation)
		{
			if (string.IsNullOrEmpty(item.Name))
			{
				throw new InvalidOperationException($"Missing element name");
			}
			if (Find(item.Name) != null)
			{
				throw new InvalidOperationException($"Element with name '{item.Name}' already exists");
			}
		}
	}

	protected override void OnAdd(TItem item)
	{
		base.OnAdd(item);
		if (!Server.DisableValidation)
		{
			mapByName.Add(item.Name, item);
		}
	}

	protected override void OnRemove(TItem item)
	{
		base.OnRemove(item);
		if (!Server.DisableValidation)
		{
			mapByName.Remove(item.Name);
		}
	}

	internal override void ShallowClear()
	{
		base.ShallowClear();
		mapByName.Clear();
	}

	public bool Contains(string name)
	{
		return Find(name) != null;
	}

	public TItem Find(string name)
	{
		if (!Server.DisableValidation)
		{
			if (mapByName.TryGetValue(name, out var value))
			{
				return value;
			}
			return null;
		}
		return this.FirstOrDefault((TItem item) => nameComparer.Equals(name, item.Name));
	}

	public TItem Get(string name)
	{
		TItem val = Find(name);
		if (val == null)
		{
			string message = $"Element with name '{name}' does not exist";
			throw new InvalidOperationException(message);
		}
		return val;
	}

	public void Remove(string name)
	{
		Remove(Get(name));
	}

	internal void OnRename(TItem obj, string newName)
	{
		if (!Server.DisableValidation)
		{
			TItem val = Find(newName);
			if (val != null && val != obj)
			{
				throw new InvalidOperationException($"Element with name '{newName}' already exists");
			}
			mapByName.Remove(obj.Name);
			mapByName.Add(newName, obj);
		}
	}

	internal override void Update(ObjectCollection<TParent, TItem> otherBase, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		NamedObjectCollection<TParent, TItem> namedObjectCollection = (NamedObjectCollection<TParent, TItem>)otherBase;
		List<TItem> list = new List<TItem>();
		foreach (TItem element in namedObjectCollection.elements)
		{
			TItem current = element;
			TItem val = Find(current.ID);
			if (val == null)
			{
				val = Find(current.Name);
				if (val != null && val.ID != 0uL)
				{
					val = null;
				}
			}
			if (val != null)
			{
				TItem other = current;
				val.Update(other, objectMap);
				list.Add(val);
				TParent val2 = base.Parent;
				val.Parent = val2;
			}
			else
			{
				current.UpdateNew(objectMap);
				list.Add(current);
				TParent val3 = base.Parent;
				current.Parent = val3;
			}
		}
		elements = list;
		if (Server.DisableValidation)
		{
			return;
		}
		mapByName = new Dictionary<string, TItem>(nameComparer);
		foreach (TItem item in list)
		{
			TItem current2 = item;
			mapByName.Add(current2.Name, current2);
		}
	}

	internal override void Compare(ObjectCollection<TParent, TItem> otherBase, CompareSchemaOpts opts)
	{
		NamedObjectCollection<TParent, TItem> namedObjectCollection = (NamedObjectCollection<TParent, TItem>)otherBase;
		if (base.Count != namedObjectCollection.Count)
		{
			throw new CompareSchemaException(base.Parent, namedObjectCollection.Parent, "Different number of child {0} objects: expected {1}, got {2}", typeof(TItem).Name, base.Count, namedObjectCollection.Count);
		}
		for (int i = 0; i < base.Count; i++)
		{
			TItem val = base[i];
			TItem val2 = namedObjectCollection.Find(val.Name);
			if (val2 == null)
			{
				throw new CompareSchemaException(base.Parent, namedObjectCollection.Parent, "Could not find child {0} object '{1}'", typeof(TItem).Name, val.Name);
			}
			val.Compare(val2, opts);
		}
	}
}
