using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryActionCollection<T> : OrderedCollectionBase<T> where T : QueryAction
{
	private const int MaxQueryActionsInCollection = 10;

	private QueryRule _Parent;

	private Dictionary<Guid, T> _QueryActionIds;

	internal QueryRule Parent
	{
		get
		{
			return _Parent;
		}
		set
		{
			_Parent = value;
			using IEnumerator<T> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				current.Parent = value;
			}
		}
	}

	public T this[Guid id] => _QueryActionIds[id];

	public override bool IsReadOnly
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

	private QueryActionCollection()
		: base(int.MaxValue)
	{
		_QueryActionIds = new Dictionary<Guid, T>();
	}

	internal QueryActionCollection(QueryRule parent)
		: this()
	{
		Parent = parent;
	}

	internal QueryActionCollection<T> Copy(QueryRule targetParent)
	{
		QueryActionCollection<T> queryActionCollection = new QueryActionCollection<T>(targetParent);
		using IEnumerator<T> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			queryActionCollection.Add((T)current.Copy(targetParent));
		}
		return queryActionCollection;
	}

	public bool Contains(Guid id)
	{
		return _QueryActionIds.ContainsKey(id);
	}

	internal new bool Remove(T item)
	{
		return base.Remove(item);
	}

	protected override void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	protected override void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}

	protected override void OnPreAddInternal(T queryAction)
	{
		if (_QueryActionIds.ContainsKey(queryAction.Id))
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.QueryRules_ObjectAlreadyExistsInCollection_Parameterized), "Id", queryAction.Id.ToString()));
		}
		if (base.Count >= 10)
		{
			throw new ArgumentException(string.Format(StringResourceManager.GetString(LocStringId.ResultBlocks_CollectionIsFull), 10));
		}
		_QueryActionIds.Add(queryAction.Id, queryAction);
	}

	protected override void OnSerializationInitialize()
	{
		_QueryActionIds = new Dictionary<Guid, T>();
	}

	protected override void OnPreRemoveInternal(T queryAction)
	{
		_QueryActionIds.Remove(queryAction.Id);
	}

	protected override void OnPreClearInternal()
	{
		_QueryActionIds.Clear();
	}
}
