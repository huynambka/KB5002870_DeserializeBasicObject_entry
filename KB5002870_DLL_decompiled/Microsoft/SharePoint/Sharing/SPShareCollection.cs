using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareCollection : ICollection<SPShare>, IEnumerable<SPShare>, IEnumerable
{
	private List<SPShare> shareCollection;

	int ICollection<SPShare>.Count => shareCollection.Count;

	bool ICollection<SPShare>.IsReadOnly => false;

	public int Count => shareCollection.Count;

	public bool IsReadOnly => false;

	public SPShareCollection()
	{
		shareCollection = new List<SPShare>();
	}

	internal SPShareCollection(IEnumerable<SPShare> sharesList)
	{
		shareCollection = new List<SPShare>(sharesList);
	}

	void ICollection<SPShare>.Add(SPShare item)
	{
		shareCollection.Add(item);
	}

	void ICollection<SPShare>.Clear()
	{
		shareCollection.Clear();
	}

	bool ICollection<SPShare>.Contains(SPShare item)
	{
		return shareCollection.Contains(item);
	}

	void ICollection<SPShare>.CopyTo(SPShare[] array, int arrayIndex)
	{
		shareCollection.CopyTo(array, arrayIndex);
	}

	bool ICollection<SPShare>.Remove(SPShare item)
	{
		return shareCollection.Remove(item);
	}

	IEnumerator<SPShare> IEnumerable<SPShare>.GetEnumerator()
	{
		return shareCollection.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return shareCollection.GetEnumerator();
	}

	private IEnumerator GetEnumerator()
	{
		return shareCollection.GetEnumerator();
	}

	public void Add(SPShare item)
	{
		shareCollection.Add(item);
	}

	public void Clear()
	{
		shareCollection.Clear();
	}

	public bool Contains(SPShare item)
	{
		return shareCollection.Contains(item);
	}

	public void CopyTo(SPShare[] array, int arrayIndex)
	{
		shareCollection.CopyTo(array, arrayIndex);
	}

	public bool Remove(SPShare item)
	{
		return shareCollection.Remove(item);
	}

	public bool ContainsShareId(Guid shareId)
	{
		return shareCollection.Exists((SPShare share) => share.Id == shareId);
	}

	public SPShare FindShareById(Guid shareId)
	{
		return shareCollection.Find((SPShare share) => share.Id == shareId);
	}

	public bool RemoveShareById(Guid shareId)
	{
		SPShare item = shareCollection.Find((SPShare share) => share.Id == shareId);
		return shareCollection.Remove(item);
	}
}
