using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryRuleGroupCollection : IEnumerable<QueryRuleGroup>, IEnumerable
{
	private class LastModifiedComparer : IComparer<QueryRuleGroup>
	{
		public int Compare(QueryRuleGroup x, QueryRuleGroup y)
		{
			if (x == null || y == null)
			{
				throw new InvalidOperationException();
			}
			return x.LastModified.CompareTo(y.LastModified);
		}
	}

	private class CreationDateComparer : IComparer<QueryRuleGroup>
	{
		public int Compare(QueryRuleGroup x, QueryRuleGroup y)
		{
			if (x == null || y == null)
			{
				throw new InvalidOperationException();
			}
			return x.LastModified.CompareTo(y.LastModified);
		}
	}

	private List<QueryRuleGroup> _Groups;

	private Dictionary<Guid, QueryRuleGroup> _GroupsById;

	private Dictionary<string, List<QueryRuleGroup>> _GroupsByName;

	public int Count => _Groups.Count;

	public QueryRuleGroup this[int index] => _Groups[index];

	public List<QueryRuleGroup> this[string name] => _GroupsByName[name];

	public QueryRuleGroup this[Guid id] => _GroupsById[id];

	[DataMember]
	public bool IsReadOnly { get; internal set; }

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal SearchObjectOwner Owner { get; set; }

	[DataMember]
	private List<QueryRuleGroup> Groups
	{
		get
		{
			return _Groups;
		}
		set
		{
			_GroupsById = new Dictionary<Guid, QueryRuleGroup>();
			_GroupsByName = new Dictionary<string, List<QueryRuleGroup>>();
			if (value == null)
			{
				_Groups = new List<QueryRuleGroup>();
				return;
			}
			_Groups = value;
			foreach (QueryRuleGroup group in _Groups)
			{
				OnPreAddInternal(group);
			}
		}
	}

	private QueryRuleGroupCollection()
	{
		_GroupsById = new Dictionary<Guid, QueryRuleGroup>();
		_GroupsByName = new Dictionary<string, List<QueryRuleGroup>>();
	}

	internal QueryRuleGroupCollection(IQueryRuleOperations searchApplicationOrProxy, SearchObjectOwner owner)
		: this()
	{
		Manager = searchApplicationOrProxy;
		_Groups = new List<QueryRuleGroup>();
		Owner = owner;
	}

	public QueryRuleGroup CreateQueryRuleGroup(string name)
	{
		QueryRuleGroup queryRuleGroup = new QueryRuleGroup(Manager, Owner);
		queryRuleGroup.Name = name;
		queryRuleGroup.Owner = Owner;
		QueryRuleGroup queryRuleGroup2 = queryRuleGroup;
		queryRuleGroup2.Update();
		AddInternal(queryRuleGroup2);
		return queryRuleGroup2;
	}

	public bool RemoveQueryRuleGroup(QueryRuleGroup queryRuleGroup)
	{
		ThrowIfReadOnly();
		DataVerification.ThrowIfNull(queryRuleGroup, "queryRuleGroup");
		queryRuleGroup.ThrowIfReadonly(queryRuleGroup.GetType().Name);
		queryRuleGroup.ThrowIfNotEditable();
		int num = IndexOf(queryRuleGroup);
		if (num > -1)
		{
			Manager.RemoveQueryRuleGroup(queryRuleGroup);
			RemoveInternal(queryRuleGroup);
			queryRuleGroup.MarkAsDeleted();
		}
		return num > -1;
	}

	public int IndexOf(QueryRuleGroup queryRuleGroup)
	{
		DataVerification.ThrowIfNull(queryRuleGroup, "queryRuleGroup");
		return _Groups.FindIndex((QueryRuleGroup currItem) => object.ReferenceEquals(currItem, queryRuleGroup));
	}

	public IEnumerator<QueryRuleGroup> GetEnumerator()
	{
		return _Groups.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _Groups.GetEnumerator();
	}

	internal void AddInternal(QueryRuleGroup group)
	{
		OnPreAddInternal(group);
		_Groups.Add(group);
	}

	internal bool RemoveInternal(QueryRuleGroup group)
	{
		int num = IndexOf(group);
		if (num > -1)
		{
			OnPreRemoveInternal(group);
			_Groups.RemoveAt(num);
		}
		return num > -1;
	}

	private void OnPreAddInternal(QueryRuleGroup group)
	{
		if (_GroupsById.ContainsKey(group.Id))
		{
			throw new ArgumentException("Group with the same id already exists");
		}
		List<QueryRuleGroup> list = null;
		if (_GroupsByName.ContainsKey(group.Name))
		{
			list = _GroupsByName[group.Name];
		}
		else
		{
			list = new List<QueryRuleGroup>();
			_GroupsByName.Add(group.Name, list);
		}
		list.Add(group);
		_GroupsById.Add(group.Id, group);
	}

	private void OnPreRemoveInternal(QueryRuleGroup group)
	{
		_GroupsByName.Remove(group.Name);
		_GroupsById.Remove(group.Id);
	}

	internal void SortByLastModified()
	{
		_Groups.Sort(new LastModifiedComparer());
	}

	internal void SortByCreationDate()
	{
		_Groups.Sort(new CreationDateComparer());
	}

	private void ThrowIfReadOnly()
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, GetType().Name);
	}
}
