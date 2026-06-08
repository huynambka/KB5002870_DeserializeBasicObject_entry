using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryRuleGroupMembersCollection : OrderedCollectionBase<QueryRule>
{
	private QueryRuleGroup _Parent;

	private Dictionary<Guid, QueryRule> _RulesById;

	internal QueryRuleGroup Parent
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

	public QueryRule this[Guid id] => _RulesById[id];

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

	internal QueryRuleGroupMembersCollection(QueryRuleGroup parent)
		: this()
	{
		_Parent = parent;
	}

	internal QueryRuleGroupMembersCollection()
		: base(int.MaxValue)
	{
		_RulesById = new Dictionary<Guid, QueryRule>();
	}

	public bool Contains(Guid id)
	{
		return _RulesById.ContainsKey(id);
	}

	public void Add(QueryRule rule, GroupProcessingDirective processingDirective)
	{
		OnPreChange();
		ThrowIfInvalidAdd(rule);
		AddInternal(rule);
		rule.GroupId = Parent.Id;
		rule.ProcessingDirective = processingDirective;
		OnAfterChange();
	}

	public override bool Remove(QueryRule queryRule)
	{
		OnPreChange();
		if (queryRule == null)
		{
			throw new ArgumentNullException("queryRule");
		}
		QueryRule item = this[queryRule.Id];
		if (base.Remove(item))
		{
			queryRule.ProcessingDirective = GroupProcessingDirective.Continue;
			queryRule.GroupId = null;
			return true;
		}
		return false;
	}

	public bool Remove(Guid queryRuleId)
	{
		QueryRule queryRule = this[queryRuleId];
		if (base.Remove(queryRule))
		{
			queryRule.ProcessingDirective = GroupProcessingDirective.Continue;
			queryRule.GroupId = null;
			return true;
		}
		return false;
	}

	private void ThrowIfInvalidAdd(QueryRule rule)
	{
		if (rule.GroupId.HasValue)
		{
			throw new InvalidOperationException("Cannot move the query rule which is already part of a query rule group");
		}
		if (!Parent.Owner.Equals(rule.Owner))
		{
			throw new InvalidOperationException("Cannot move query rule to a group which is not at the same level");
		}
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

	protected override void OnPreAddInternal(QueryRule queryRule)
	{
		if (_RulesById.ContainsKey(queryRule.Id))
		{
			throw new ArgumentException("Query rule already exists");
		}
		_RulesById.Add(queryRule.Id, queryRule);
	}

	protected override void OnSerializationInitialize()
	{
		_RulesById = new Dictionary<Guid, QueryRule>();
	}

	protected override void OnPreRemoveInternal(QueryRule queryRule)
	{
		if (queryRule.GroupId == Parent.Id)
		{
			_RulesById.Remove(queryRule.Id);
		}
	}

	protected override void OnPreClearInternal()
	{
		_RulesById.Clear();
	}
}
