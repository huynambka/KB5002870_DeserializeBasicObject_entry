using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UserSegmentTermCollection : IEnumerable<Guid>, IEnumerable
{
	private UserSegment _Parent;

	private List<Guid> _Items;

	internal UserSegment Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	public Guid this[int index] => _Items[index];

	public int Count => _Items.Count;

	[DataMember]
	private List<Guid> Items
	{
		get
		{
			return _Items;
		}
		set
		{
			if (value == null)
			{
				_Items = new List<Guid>();
			}
			_Items = value;
		}
	}

	internal UserSegmentTermCollection(UserSegment parent)
	{
		_Parent = parent;
		_Items = new List<Guid>();
	}

	internal UserSegmentTermCollection()
	{
		_Items = new List<Guid>();
	}

	public bool Contains(Guid userSegmentTerm)
	{
		return _Items.Contains(userSegmentTerm);
	}

	public int IndexOf(Guid item)
	{
		return _Items.FindIndex((Guid currItem) => currItem.Equals(item));
	}

	public void Add(Guid item)
	{
		OnPreChange();
		AddInternal(item);
		OnAfterChange();
	}

	public void Clear()
	{
		OnPreChange();
		_Items.Clear();
		OnAfterChange();
	}

	public bool Remove(Guid item)
	{
		OnPreChange();
		int num = IndexOf(item);
		if (num > -1)
		{
			_Items.RemoveAt(num);
			OnAfterChange();
		}
		return num > -1;
	}

	public void CopyTo(Guid[] array, int arrayIndex)
	{
		_Items.CopyTo(array, arrayIndex);
	}

	public IEnumerator<Guid> GetEnumerator()
	{
		return _Items.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Guid>)_Items).GetEnumerator();
	}

	internal void AddInternal(Guid item)
	{
		int num = IndexOf(item);
		if (num > -1)
		{
			throw new ArgumentException(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection));
		}
		_Items.Add(item);
	}

	private void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	private void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}
}
