using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Generic;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class GenericCollection<T> : IEnumerable<T>, ICollection, IEnumerable where T : class
{
	private List<T> internalCollection;

	private int version;

	public int Count
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			return InternalCollection.Count;
		}
	}

	public bool IsSynchronized
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			return true;
		}
	}

	public object SyncRoot
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			return this;
		}
	}

	public T this[int index]
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return InternalCollection[index];
		}
	}

	internal List<T> InternalCollection => internalCollection;

	internal int Version => version;

	internal GenericCollection()
	{
		throw new InvalidOperationException();
	}

	internal GenericCollection(Collection<T> collection)
	{
		internalCollection = new List<T>(collection);
		version = 1;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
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
				throw new ArgumentException(Resources.GetString("ErrorArrayNotLargeEnough"), "array");
			}
			T[] array2 = (T[])array;
			foreach (T item in InternalCollection)
			{
				array2[index] = item;
				index++;
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public void CopyTo(T[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public IEnumerator<T> GetEnumerator()
	{
		return new StandardEnumerator<T>(this);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return InternalCollection.GetEnumerator();
	}

	internal virtual void Insert(T item)
	{
		MarkAsModified();
		InternalCollection.Add(item);
	}

	internal void MarkAsModified()
	{
		checked
		{
			version++;
		}
	}

	internal void Remove(T item)
	{
		MarkAsModified();
		InternalCollection.Remove(item);
	}

	internal void UpdatePagedCollection(Collection<T> collection)
	{
		MarkAsModified();
		internalCollection = new List<T>(collection);
	}
}
