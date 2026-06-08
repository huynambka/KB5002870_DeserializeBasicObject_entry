using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class MetadataObjectCollection<T, P> : ICollection<T>, IEnumerable<T>, IEnumerable, IMetadataObjectCollection, INotifyObjectIdChange, ITxObject where T : MetadataObject where P : MetadataObject
{
	internal class Body : IMetadataObjectCollectionBody, ITxObjectBody
	{
		internal List<T> List { get; private set; }

		internal Dictionary<ObjectId, T> MapById { get; private set; }

		internal HashSet<T> Hashset { get; private set; }

		internal MetadataObjectCollection<T, P> Owner { get; private set; }

		internal Body CreatedFrom { get; set; }

		internal TxSavepoint Savepoint { get; set; }

		ITxObject ITxObjectBody.Owner => Owner;

		TxSavepoint ITxObjectBody.Savepoint
		{
			get
			{
				return Savepoint;
			}
			set
			{
				Savepoint = value;
			}
		}

		ITxObjectBody ITxObjectBody.CreatedFrom
		{
			get
			{
				return CreatedFrom;
			}
			set
			{
				CreatedFrom = (Body)value;
			}
		}

		IEnumerable<MetadataObject> IMetadataObjectCollectionBody.AllObjects => List.Cast<MetadataObject>();

		internal Body(MetadataObjectCollection<T, P> owner)
		{
			List = new List<T>();
			MapById = new Dictionary<ObjectId, T>();
			Hashset = new HashSet<T>();
			Owner = owner;
		}

		internal virtual void CopyFrom(Body other, CopyContext context)
		{
			List.Clear();
			List.AddRange(other.List);
			Hashset.Clear();
			foreach (T item in other.Hashset)
			{
				Hashset.Add(item);
			}
			MapById.Clear();
			foreach (ObjectId key in other.MapById.Keys)
			{
				MapById[key] = other.MapById[key];
			}
		}

		void ITxObjectBody.CopyFrom(ITxObjectBody other, CopyContext context)
		{
			CopyFrom((Body)other, context);
		}
	}

	private P parentObject;

	private Body body;

	private ObjectType itemType;

	internal ObjectType ItemType => itemType;

	internal virtual Body _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = value;
		}
	}

	public P Parent
	{
		get
		{
			return parentObject;
		}
		internal set
		{
			parentObject = value;
		}
	}

	public int Count => _Body.List.Count;

	public bool IsReadOnly => false;

	internal T this[ObjectId id]
	{
		get
		{
			if (_Body.MapById.ContainsKey(id))
			{
				return _Body.MapById[id];
			}
			throw new ArgumentException(TomSR.Exception_CannotFindItemWithId(id.ToString()), "id");
		}
	}

	public T this[int index]
	{
		get
		{
			if (index < 0 || index >= _Body.List.Count)
			{
				throw new ArgumentOutOfRangeException("index", index, string.Empty);
			}
			return _Body.List[index];
		}
	}

	bool ICollection<T>.IsReadOnly => IsReadOnly;

	int ICollection<T>.Count => Count;

	ObjectType IMetadataObjectCollection.ItemType => ItemType;

	MetadataObject IMetadataObjectCollection.Owner => Parent;

	ITxObjectBody ITxObject.Body
	{
		get
		{
			return _Body;
		}
		set
		{
			_Body = (Body)value;
		}
	}

	public MetadataObjectCollection(ObjectType itemType, P parent)
	{
		this.itemType = itemType;
		parentObject = parent;
		body = new Body(this);
	}

	internal virtual Body CreateBody()
	{
		return new Body(this);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _Body.List.GetEnumerator();
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_Body.List.CopyTo(array, arrayIndex);
	}

	internal T FindById(ObjectId id)
	{
		if (!_Body.MapById.ContainsKey(id))
		{
			return null;
		}
		return _Body.MapById[id];
	}

	internal T GetById(ObjectId id)
	{
		if (!_Body.MapById.ContainsKey(id))
		{
			throw new ArgumentException($"Cannot find item with ID '{id.ToString()}' in the collection", "id");
		}
		return _Body.MapById[id];
	}

	internal bool Contains(ObjectId id)
	{
		return _Body.MapById.ContainsKey(id);
	}

	public bool Contains(T metadataObject)
	{
		return _Body.Hashset.Contains(metadataObject);
	}

	internal int IndexOf(ObjectId id)
	{
		return _Body.List.IndexOf(_Body.MapById[id]);
	}

	public int IndexOf(T metadataObject)
	{
		return _Body.List.IndexOf(metadataObject);
	}

	public void Add(T metadataObject)
	{
		ValidateCanAdd(metadataObject);
		OnItemAdding(metadataObject);
		_Body.List.Add(metadataObject);
		_Body.Hashset.Add(metadataObject);
		if (metadataObject.Id != ObjectId.Null)
		{
			_Body.MapById[metadataObject.Id] = metadataObject;
		}
		OnItemAdded(metadataObject);
	}

	public bool Remove(T metadataObject)
	{
		if (!IsItemPresent(metadataObject))
		{
			return false;
		}
		ValidateCanRemove(metadataObject);
		OnItemRemoving(metadataObject);
		_Body.List.Remove(metadataObject);
		_Body.Hashset.Remove(metadataObject);
		if (metadataObject.Id != ObjectId.Null)
		{
			_Body.MapById.Remove(metadataObject.Id);
		}
		OnItemRemoved(metadataObject);
		return true;
	}

	internal void Remove(ObjectId id)
	{
		if (id == ObjectId.Null)
		{
			throw new ArgumentNullException("id", "Id cannot be null");
		}
		CheckCanRemove(id, out var metadataObject);
		OnItemRemoving(metadataObject);
		_Body.List.Remove(metadataObject);
		_Body.Hashset.Remove(metadataObject);
		_Body.MapById.Remove(id);
		OnItemRemoved(metadataObject);
	}

	public void Clear()
	{
		List<T> list = new List<T>(_Body.List);
		foreach (T item in list)
		{
			Remove(item);
		}
	}

	void INotifyObjectIdChange.NotifyIdChanging(MetadataObject obj, ObjectId newId)
	{
		Utils.Verify(obj is T);
		if (!Contains((T)obj) || !_Body.MapById.ContainsKey(newId))
		{
			return;
		}
		throw new ArgumentException($"Collection already contains an object with key '{newId}'");
	}

	void INotifyObjectIdChange.NotifyIdChanged(MetadataObject obj, ObjectId oldId)
	{
		Utils.Verify(obj is T);
		if (Contains((T)obj))
		{
			_Body.MapById.Remove(oldId);
			_Body.MapById[obj.Id] = (T)obj;
		}
	}

	private bool IsItemPresent(T item)
	{
		if (_Body.Hashset.Contains(item) && _Body.List.Contains(item))
		{
			if (!item.Id.IsNull)
			{
				return _Body.MapById.ContainsKey(item.Id);
			}
			return true;
		}
		return false;
	}

	internal virtual void ValidateCanAdd(T metadataObject)
	{
		if (metadataObject.Parent != null && metadataObject.Parent != Parent)
		{
			throw new ArgumentException("Cannot add object to the collection because the object already belongs to another collection.");
		}
		if (_Body.Hashset.Contains(metadataObject))
		{
			throw new ArgumentException("Object already exists in the collection");
		}
		if (!metadataObject.Id.IsNull && _Body.MapById.ContainsKey(metadataObject.Id))
		{
			throw new ArgumentException($"Object with ID '{metadataObject.Id.ToString()}' already exists in the collection");
		}
		P parent = Parent;
		int compatLevelRequirement = metadataObject.CompatLevelRequirement;
		P parent2 = Parent;
		parent.ValidateCompatLevelRequirement(compatLevelRequirement, $"[{parent2.GetFormattedObjectPath()}].[{metadataObject.CompatLevelRequestingPath}]");
	}

	internal void ValidateCanRemove(T metadataObject)
	{
		if (!_Body.Hashset.Contains(metadataObject))
		{
			throw new ArgumentException("Object does not exist in the collection", "metadataObject");
		}
		if (!metadataObject.Id.IsNull && (!_Body.MapById.ContainsKey(metadataObject.Id) || _Body.MapById[metadataObject.Id] != metadataObject))
		{
			throw new ArgumentException("Object does not exist in the collection", "metadataObject");
		}
	}

	private void CheckCanRemove(ObjectId id, out T metadataObject)
	{
		if (!_Body.MapById.TryGetValue(id, out metadataObject))
		{
			throw new ArgumentException($"Object with ID '{id.ToString()}' does not exist in the collection", "id");
		}
		ValidateCanRemove(metadataObject);
	}

	internal virtual void OnItemAdding(T item)
	{
		ObjectChangeTracker.RegisterObjectAdding(item, this);
	}

	internal virtual void OnItemAdded(T item)
	{
		item.Parent = parentObject;
		ObjectChangeTracker.RegisterObjectAdded(item, this);
	}

	internal virtual void OnItemRemoving(T item)
	{
		ObjectChangeTracker.RegisterObjectRemoving(item, this);
	}

	internal virtual void OnItemRemoved(T item)
	{
		item.Parent = null;
		P lastParent = parentObject;
		item.LastParent = lastParent;
		ObjectChangeTracker.RegisterObjectRemoved(item, this);
	}

	internal virtual void CopyFrom(MetadataObjectCollection<T, P> other, CopyContext copyContext)
	{
		CompareWith(other, copyContext, delegate(T item)
		{
			if ((copyContext.Flags & CopyFlags.IgnoreInferredObjects) != CopyFlags.IgnoreInferredObjects || !ObjectTreeHelper.IsInferredObject(item))
			{
				Remove(item);
			}
		}, delegate(T item)
		{
			if ((copyContext.Flags & CopyFlags.IgnoreInferredObjects) != CopyFlags.IgnoreInferredObjects || !ObjectTreeHelper.IsInferredObject(item))
			{
				T metadataObject = item.CloneInternal<T>(copyContext);
				metadataObject.Parent = null;
				Add(metadataObject);
			}
		}, delegate(T thisItem, T otherItem)
		{
			thisItem.CopyFrom(otherItem, copyContext);
		});
	}

	internal abstract void CompareWith(MetadataObjectCollection<T, P> other, CopyContext copyContext, Action<T> invokeOnRemoved, Action<T> invokeOnAdded, Action<T, T> invokeOnMatching);

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	bool ICollection<T>.Remove(T item)
	{
		return Remove(item);
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		CopyTo(array, arrayIndex);
	}

	void ICollection<T>.Clear()
	{
		Clear();
	}

	IEnumerable<MetadataObject> IMetadataObjectCollection.GetObjects()
	{
		foreach (T item2 in _Body.List)
		{
			yield return item2;
		}
	}

	void IMetadataObjectCollection.Remove(MetadataObject obj)
	{
		if (!(obj is T))
		{
			throw Utils.CreateOopsException("Attempt to remove object of type '{0}' from collection of '{1}'", obj.GetType().Name, typeof(T).Name);
		}
		Remove((T)obj);
	}

	void IMetadataObjectCollection.Add(MetadataObject obj)
	{
		if (!(obj is T))
		{
			throw Utils.CreateOopsException("Attempt to add object of type '{0}' to collection of '{1}'", obj.GetType().Name, typeof(T).Name);
		}
		Add((T)obj);
	}

	ITxObjectBody ITxObject.CreateBody()
	{
		return CreateBody();
	}

	void ITxObject.NotifyBodyReverted()
	{
	}
}
