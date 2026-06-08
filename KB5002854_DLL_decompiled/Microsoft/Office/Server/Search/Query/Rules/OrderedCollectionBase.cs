using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public abstract class OrderedCollectionBase<T> : IEnumerable<T>, IEnumerable
{
	protected List<T> _OrderedItems;

	[DataMember]
	public int MaxSize { get; private set; }

	public T this[int index] => _OrderedItems[index];

	public abstract bool IsReadOnly { get; }

	public int Count => _OrderedItems.Count;

	[DataMember]
	private List<T> OrderedItems
	{
		get
		{
			return _OrderedItems;
		}
		set
		{
			if (value == null)
			{
				_OrderedItems = new List<T>();
			}
			_OrderedItems = value;
			OnSerializationInitialize();
			foreach (T orderedItem in _OrderedItems)
			{
				OnPreAddInternal(orderedItem);
			}
		}
	}

	internal OrderedCollectionBase(int maxSize = int.MaxValue)
	{
		MaxSize = maxSize;
		_OrderedItems = new List<T>();
	}

	public int IndexOf(T item)
	{
		object obj = item;
		if (obj == null)
		{
			throw new ArgumentNullException("item");
		}
		if (obj.GetType().IsClass)
		{
			return _OrderedItems.FindIndex((T currItem) => object.ReferenceEquals(currItem, item));
		}
		return _OrderedItems.FindIndex((T currItem) => currItem.Equals(item));
	}

	protected abstract void OnPreChange();

	protected abstract void OnAfterChange();

	protected virtual void OnPreAddInternal(T item)
	{
	}

	protected virtual void OnPreRemoveInternal(T item)
	{
	}

	protected virtual void OnPreClearInternal()
	{
	}

	protected virtual void OnSerializationInitialize()
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _OrderedItems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<T>)_OrderedItems).GetEnumerator();
	}

	internal virtual void Add(T item)
	{
		OnPreChange();
		AddInternal(item);
		OnAfterChange();
	}

	internal virtual void AddInternal(T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		int num = IndexOf(item);
		if (num > -1)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection));
		}
		if (Count >= MaxSize)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_CollectionIsFull), MaxSize));
		}
		OnPreAddInternal(item);
		_OrderedItems.Add(item);
	}

	public void MoveTo(int index, T item)
	{
		OnPreChange();
		if (index < 0 || index >= _OrderedItems.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = IndexOf(item);
		if (num == -1)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryRules_ObjectNotFoundInCollection));
		}
		_OrderedItems.RemoveAt(num);
		_OrderedItems.Insert(index, item);
		OnAfterChange();
	}

	public void Clear()
	{
		OnPreChange();
		OnPreClearInternal();
		_OrderedItems.Clear();
		OnAfterChange();
	}

	public virtual bool Remove(T item)
	{
		OnPreChange();
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		int num = IndexOf(item);
		if (num > -1)
		{
			OnPreRemoveInternal(item);
			_OrderedItems.RemoveAt(num);
			OnAfterChange();
		}
		return num > -1;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_OrderedItems.CopyTo(array, arrayIndex);
	}

	public virtual bool Contains(T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return IndexOf(item) > -1;
	}
}
