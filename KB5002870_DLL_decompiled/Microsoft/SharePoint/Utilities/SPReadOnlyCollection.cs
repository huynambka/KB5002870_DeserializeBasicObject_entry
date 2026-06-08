using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPReadOnlyCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	private ICollection<T> m_collection;

	bool ICollection<T>.IsReadOnly => true;

	int ICollection<T>.Count => m_collection.Count;

	internal SPReadOnlyCollection(ICollection<T> collection)
	{
		m_collection = collection;
	}

	public virtual void Add(T contentType)
	{
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	void ICollection<T>.CopyTo(T[] array, int arrayIndex)
	{
		m_collection.CopyTo(array, arrayIndex);
	}

	void ICollection<T>.Clear()
	{
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	public virtual bool Contains(T s)
	{
		return m_collection.Contains(s);
	}

	public virtual bool Remove(T s)
	{
		throw new SecurityException(SPResource.GetString("AccessDenied"));
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		IEnumerable collection = m_collection;
		return collection.GetEnumerator();
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return m_collection.GetEnumerator();
	}
}
