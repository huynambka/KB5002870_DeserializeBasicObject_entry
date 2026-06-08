using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class CollectionBase : IEnumerable
{
	private int version;

	private SPBaseCollection collection;

	public int Count => InternalCollection.Count;

	internal int Version => version;

	internal SPBaseCollection InternalCollection
	{
		get
		{
			return collection;
		}
		set
		{
			MarkAsModified();
			collection = value;
		}
	}

	private CollectionBase()
	{
	}

	internal CollectionBase(SPBaseCollection baseCollection)
	{
		InternalCollection = baseCollection;
		version = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator GetEnumerator()
	{
		return new StandardEnumerator(this);
	}

	internal abstract object GetItem(int index);

	internal void MarkAsModified()
	{
		checked
		{
			version++;
		}
	}
}
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class CollectionBase<T> : IEnumerable<T>, ICollection, IEnumerable where T : class
{
	private int version;

	private SPBaseCollection collection;

	public T this[int index]
	{
		get
		{
			if (index < 0 || index > checked(Count - 1))
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return GetItem(index);
		}
	}

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return InternalCollection.Count;
		}
	}

	public bool IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((ICollection)InternalCollection).IsSynchronized;
		}
	}

	public object SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ((ICollection)InternalCollection).SyncRoot;
		}
	}

	internal int Version => version;

	internal SPBaseCollection InternalCollection
	{
		get
		{
			return collection;
		}
		set
		{
			MarkAsModified();
			collection = value;
		}
	}

	internal CollectionBase()
	{
	}

	internal CollectionBase(SPBaseCollection baseCollection)
	{
		InternalCollection = baseCollection;
		version = 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<T> GetEnumerator()
	{
		return new StandardEnumerator<T>(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(Array array, int index)
	{
		CommonUtilities.ConfirmNotNull(array, "array");
		if (index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		checked
		{
			if (Count + index > array.Length)
			{
				throw new ArgumentException("ErrorArrayNotLargeEnough", "array");
			}
			T[] array2 = (T[])array;
			foreach (object item in InternalCollection)
			{
				array2[index] = CreateItemInstance(item);
				index++;
			}
		}
	}

	internal abstract T GetItem(int index);

	internal abstract T CreateItemInstance(object itemToWrap);

	internal void MarkAsModified()
	{
		checked
		{
			version++;
		}
	}

	internal void ValidateIndex(int index)
	{
		if (index < 0 || index >= InternalCollection.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}
}
