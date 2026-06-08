using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class ObjectCollection<TParent, TItem> : IObjectCollection<TItem>, IList<TItem>, ICollection<TItem>, IEnumerable<TItem>, IEnumerable where TParent : MetadataObject where TItem : MetadataObject
{
	protected List<TItem> elements = new List<TItem>();

	private Dictionary<ObjectId, TItem> mapById = new Dictionary<ObjectId, TItem>();

	private TParent parent;

	public TParent Parent => parent;

	public TItem this[int index]
	{
		get
		{
			return elements[index];
		}
		set
		{
			TItem val = elements[index];
			if (val != value)
			{
				PrepareMutation();
				CheckAdd(value);
				elements[index] = value;
				OnRemove(val);
				OnAdd(value);
			}
		}
	}

	public TItem this[ObjectId id] => Get(id);

	public int Count => elements.Count;

	public bool IsReadOnly => false;

	protected ObjectCollection(TParent parent)
	{
		Util.Verify(parent != null, "Cannot create a collection without the parent object");
		this.parent = parent;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return elements.GetEnumerator();
	}

	public IEnumerator<TItem> GetEnumerator()
	{
		return elements.GetEnumerator();
	}

	public int IndexOf(TItem item)
	{
		return elements.IndexOf(item);
	}

	public void Insert(int index, TItem item)
	{
		PrepareMutation();
		CheckAdd(item);
		elements.Insert(index, item);
		OnAdd(item);
	}

	public void RemoveAt(int index)
	{
		PrepareMutation();
		TItem item = elements[index];
		elements.RemoveAt(index);
		OnRemove(item);
	}

	protected virtual void CheckAdd(TItem item)
	{
		if (item == null)
		{
			throw new InvalidOperationException("Attempt to add null to an object collection");
		}
		item.CheckIfZombie();
		if (item.Parent != null && item.Parent != Parent)
		{
			throw new InvalidOperationException("Object already has a parent");
		}
		if (Contains(item))
		{
			throw new InvalidOperationException("Element already exists");
		}
	}

	protected virtual void OnAdd(TItem item)
	{
		item.Parent = parent;
	}

	protected void PrepareMutation()
	{
		TParent val = Parent;
		val.Database?.EnsureModelOperation();
	}

	protected virtual void OnRemove(TItem item)
	{
		if (item.ID != 0uL)
		{
			Database database = item.Database;
			database.AddDeletionRequest(item);
		}
		item.Parent = null;
		item.IsDeleted = true;
	}

	public void Add(TItem item)
	{
		PrepareMutation();
		CheckAdd(item);
		elements.Add(item);
		OnAdd(item);
	}

	public void Clear()
	{
		PrepareMutation();
		List<TItem> list = elements;
		elements = new List<TItem>();
		foreach (TItem item in list)
		{
			OnRemove(item);
		}
	}

	internal virtual void ShallowClear()
	{
		elements = new List<TItem>();
	}

	public bool Contains(TItem item)
	{
		return elements.Contains(item);
	}

	public void CopyTo(TItem[] array, int arrayIndex)
	{
		elements.CopyTo(array, arrayIndex);
	}

	public bool Remove(TItem item)
	{
		PrepareMutation();
		if (elements.Remove(item))
		{
			OnRemove(item);
			return true;
		}
		throw new OopsException("Object does not belong to the collection");
	}

	public void Remove(IEnumerable<TItem> items)
	{
		List<TItem> list = new List<TItem>(items);
		foreach (TItem item in list)
		{
			Remove(item);
		}
	}

	public void RemoveAll(Func<TItem, bool> pred)
	{
		Remove(elements.Where(pred));
	}

	public TItem Get(ObjectId id)
	{
		TItem val = Find(id);
		if (val == null)
		{
			throw new InvalidOperationException($"Object with id {id.value} does not exist");
		}
		return val;
	}

	public TItem Find(ObjectId id)
	{
		return elements.FirstOrDefault((TItem item) => item.ID == id);
	}

	internal virtual void Update(ObjectCollection<TParent, TItem> other, Dictionary<ObjectId, MetadataObject> objectMap)
	{
		List<TItem> list = new List<TItem>();
		foreach (TItem element in other.elements)
		{
			TItem current = element;
			TItem val = Find(current.ID);
			if (val != null)
			{
				TItem other2 = current;
				val.Update(other2, objectMap);
				list.Add(val);
				TParent val2 = parent;
				val.Parent = val2;
			}
			else
			{
				current.UpdateNew(objectMap);
				list.Add(current);
				TParent val3 = parent;
				current.Parent = val3;
			}
		}
		elements = list;
	}

	internal void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap)
	{
		foreach (TItem element in elements)
		{
			TItem current = element;
			current.UpdateNew(objectMap);
			TParent val = Parent;
			current.Parent = val;
		}
	}

	internal void CollectRequests(ScriptGenerationMode mode, RequestCollection requests)
	{
		foreach (TItem element in elements)
		{
			TItem current = element;
			if (!DDLUtil.SkipObject(current, mode))
			{
				current.CollectRequests(mode, requests);
			}
		}
	}

	internal virtual void Compare(ObjectCollection<TParent, TItem> other, CompareSchemaOpts opts)
	{
		if (Count != other.Count)
		{
			throw new CompareSchemaException(Parent, other.Parent, "Different number of child {0} objects: expected {1}, got {2}", typeof(TItem).Name, Count, other.Count);
		}
		for (int i = 0; i < Count; i++)
		{
			TItem val = this[i];
			val.Compare(other[i], opts);
		}
	}
}
