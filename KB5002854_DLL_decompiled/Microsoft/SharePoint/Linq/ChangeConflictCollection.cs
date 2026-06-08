using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Linq;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangeConflictCollection : ICollection<ObjectChangeConflict>, IEnumerable<ObjectChangeConflict>, ICollection, IEnumerable
{
	private List<ObjectChangeConflict> conflictItems;

	public int Count => conflictItems.Count;

	bool ICollection<ObjectChangeConflict>.IsReadOnly
	{
		get
		{
			ULS.SendTraceTag(6875076u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ChangeConflictCollection.IsReadOnly is not supported");
			throw new NotImplementedException();
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			ULS.SendTraceTag(6875077u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ChangeConflictCollection.IsSynchronized is not implemented");
			throw new NotImplementedException();
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			ULS.SendTraceTag(6875078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ChangeConflictCollection.SyncRoot is not implemented");
			throw new NotImplementedException();
		}
	}

	internal ChangeConflictCollection()
	{
		conflictItems = new List<ObjectChangeConflict>();
	}

	public void Add(ObjectChangeConflict item)
	{
		conflictItems.Add(item);
	}

	public void Clear()
	{
		conflictItems.Clear();
	}

	public bool Contains(ObjectChangeConflict item)
	{
		return conflictItems.Contains(item);
	}

	public void CopyTo(ObjectChangeConflict[] array, int arrayIndex)
	{
		conflictItems.CopyTo(array, arrayIndex);
	}

	public bool Remove(ObjectChangeConflict item)
	{
		return conflictItems.Remove(item);
	}

	public IEnumerator<ObjectChangeConflict> GetEnumerator()
	{
		return conflictItems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ICollection.CopyTo(Array array, int index)
	{
		conflictItems.ToArray().CopyTo(array, index);
	}

	public void ResolveAll()
	{
		ResolveAll(RefreshMode.KeepChanges);
	}

	public void ResolveAll(RefreshMode refreshMode)
	{
		ResolveAll(refreshMode, autoResolveDeletes: true);
	}

	public void ResolveAll(RefreshMode refreshMode, bool autoResolveDeletes)
	{
		foreach (ObjectChangeConflict conflictItem in conflictItems)
		{
			conflictItem.Resolve(refreshMode, autoResolveDeletes);
		}
	}
}
