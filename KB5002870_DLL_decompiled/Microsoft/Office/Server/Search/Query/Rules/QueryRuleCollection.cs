using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QueryRuleCollection : IEnumerable<QueryRule>, IEnumerable
{
	private class LastModifiedComparer : IComparer<QueryRule>
	{
		public int Compare(QueryRule x, QueryRule y)
		{
			if (x == null || y == null)
			{
				throw new InvalidOperationException();
			}
			return x.LastModified.CompareTo(y.LastModified);
		}
	}

	private class CreationDateComparer : IComparer<QueryRule>
	{
		public int Compare(QueryRule x, QueryRule y)
		{
			if (x == null || y == null)
			{
				throw new InvalidOperationException();
			}
			return x.LastModified.CompareTo(y.LastModified);
		}
	}

	private List<QueryRule> _Rules;

	private Dictionary<Guid, QueryRule> _RuleIds;

	private Dictionary<string, List<QueryRule>> _RuleNames;

	public int Count => _Rules.Count;

	public QueryRule this[int index] => _Rules[index];

	public QueryRule this[Guid id] => _RuleIds[id];

	public IList<QueryRule> this[string displayName] => _RuleNames[displayName];

	[DataMember]
	public bool IsReadOnly { get; internal set; }

	internal IQueryRuleOperations Manager { get; set; }

	[DataMember]
	internal SearchObjectOwner Owner { get; set; }

	[DataMember]
	internal int DefaultLanguageLCID { get; set; }

	[DataMember]
	private List<QueryRule> Rules
	{
		get
		{
			return _Rules;
		}
		set
		{
			_RuleIds = new Dictionary<Guid, QueryRule>();
			_RuleNames = new Dictionary<string, List<QueryRule>>();
			if (value == null)
			{
				_Rules = new List<QueryRule>();
				return;
			}
			_Rules = value;
			foreach (QueryRule rule in _Rules)
			{
				_RuleIds.Add(rule.Id, rule);
				AddToRulesByName(rule);
			}
		}
	}

	internal QueryRuleCollection(IQueryRuleOperations searchApplicationOrProxy, SearchObjectOwner owner)
	{
		Manager = searchApplicationOrProxy;
		_Rules = new List<QueryRule>();
		_RuleIds = new Dictionary<Guid, QueryRule>();
		_RuleNames = new Dictionary<string, List<QueryRule>>();
		Owner = owner;
	}

	public QueryRule CreateQueryRule(string displayName, DateTime? startDate, DateTime? endDate, bool active)
	{
		ThrowIfReadOnly();
		QueryRule queryRule = new QueryRule(Manager, Owner, IsReadOnly, DefaultLanguageLCID);
		queryRule.DisplayName = displayName;
		queryRule.StartDate = startDate;
		queryRule.EndDate = endDate;
		queryRule.IsActive = active;
		queryRule.Owner = Owner;
		queryRule.Parent = this;
		QueryRule queryRule2 = queryRule;
		queryRule2.Update();
		return queryRule2;
	}

	public void RemoveQueryRule(QueryRule queryRule)
	{
		RemoveQueryRule(queryRule, removeReadOnly: false);
	}

	internal void RemoveQueryRule(QueryRule queryRule, bool removeReadOnly)
	{
		ThrowIfReadOnly();
		DataVerification.ThrowIfNull(queryRule, "queryRule");
		if (!removeReadOnly)
		{
			queryRule.ThrowIfReadonly(queryRule.GetType().Name);
		}
		queryRule.ThrowIfNotEditable();
		Manager.RemoveQueryRule(queryRule);
		RemoveInternal(queryRule);
		queryRule.MarkAsDeleted();
	}

	internal QueryRule CopyQueryRule(QueryRule queryRule)
	{
		ThrowIfReadOnly();
		if (IndexOf(queryRule) < 0)
		{
			return null;
		}
		QueryRule queryRule2 = new QueryRule(queryRule);
		queryRule2.Update();
		AddInternal(queryRule2);
		CopyBestBets(queryRule, queryRule2);
		CopyUserSegments(queryRule, queryRule2);
		return queryRule2;
	}

	public bool Contains(Guid id)
	{
		return _RuleIds.ContainsKey(id);
	}

	public bool Contains(string displayName)
	{
		return _RuleNames.ContainsKey(displayName);
	}

	public int IndexOf(QueryRule queryRule)
	{
		if (queryRule == null)
		{
			throw new ArgumentNullException("queryRule");
		}
		return _Rules.FindIndex((QueryRule currItem) => object.ReferenceEquals(currItem, queryRule));
	}

	public IEnumerator<QueryRule> GetEnumerator()
	{
		return _Rules.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _Rules.GetEnumerator();
	}

	internal void AddInternal(QueryRule rule)
	{
		_Rules.Add(rule);
		_RuleIds.Add(rule.Id, rule);
		AddToRulesByName(rule);
	}

	internal void RemoveInternal(QueryRule rule)
	{
		int index = IndexOf(rule);
		_Rules.RemoveAt(index);
		_RuleIds.Remove(rule.Id);
		List<QueryRule> value = null;
		if (!_RuleNames.TryGetValue(rule.DisplayName, out value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			QueryRule queryRule = value[i];
			if (queryRule.Id == rule.Id)
			{
				value.RemoveAt(i);
				break;
			}
		}
		if (value.Count == 0)
		{
			_RuleNames.Remove(rule.DisplayName);
		}
	}

	private void CopyBestBets(QueryRule sourceRule, QueryRule targetRule)
	{
		if (sourceRule.AssignBestBetsAction == null)
		{
			return;
		}
		AssignBestBetsAction assignBestBetsAction = targetRule.AssignBestBetsAction;
		if (assignBestBetsAction == null)
		{
			assignBestBetsAction = (AssignBestBetsAction)targetRule.CreateQueryAction(QueryActionType.AssignBestBet);
		}
		if (targetRule.Owner.Equals(sourceRule.Owner))
		{
			foreach (Guid bestBetId in sourceRule.AssignBestBetsAction.BestBetIds)
			{
				assignBestBetsAction.BestBetIdCollection.Add(bestBetId);
			}
			return;
		}
		BestBetCollection bestBets = targetRule.Manager.GetBestBets(new SearchObjectFilter(targetRule.Owner));
		IEnumerable<BestBet> bestBetsFromIds = sourceRule.AssignBestBetsAction.BestBetIds.GetBestBetsFromIds();
		foreach (BestBet item in bestBetsFromIds)
		{
			if (bestBets.Contains(item.Url))
			{
				BestBet bestBet = bestBets[item.Url];
				assignBestBetsAction.BestBetIdCollection.Add(bestBet.Id);
			}
			else
			{
				BestBet bestBet2 = bestBets.CreateBestBet(item.Title, item.Url, item.Description, item.IsVisualBestBet, deleteIfUnused: true);
				assignBestBetsAction.BestBetIdCollection.Add(bestBet2.Id);
			}
		}
	}

	private void CopyUserSegments(QueryRule sourceRule, QueryRule targetRule)
	{
		IEnumerable<ContextCondition> enumerable = sourceRule.ContextConditions.Where((ContextCondition i) => i.Type == ContextConditionType.UserSegment);
		if (enumerable.Count() == 0)
		{
			return;
		}
		if (targetRule.Owner.Equals(sourceRule.Owner))
		{
			foreach (ContextCondition item in enumerable)
			{
				targetRule.ContextConditions.Add(item.Copy(targetRule));
			}
			return;
		}
		UserSegmentCollection userSegments = targetRule.Manager.GetUserSegments(new SearchObjectFilter(targetRule.Owner));
		UserSegmentCollection userSegments2 = sourceRule.Manager.GetUserSegments(new SearchObjectFilter(sourceRule.Owner));
		foreach (ContextCondition item2 in enumerable)
		{
			UserSegment userSegment = null;
			if (userSegments2.Contains(((UserSegmentContextCondition)item2).UserSegmentId))
			{
				userSegment = userSegments2[((UserSegmentContextCondition)item2).UserSegmentId];
			}
			if (userSegment == null)
			{
				continue;
			}
			UserSegment userSegment2 = null;
			UserSegmentContextCondition userSegmentContextCondition = (UserSegmentContextCondition)item2.Copy(targetRule);
			if (userSegments.Contains(userSegment.DisplayName))
			{
				userSegment2 = userSegments[userSegment.DisplayName];
			}
			else
			{
				userSegment2 = userSegments.CreateUserSegment(userSegment.DisplayName, userSegment.Description, userSegment.DeleteIfUnused);
				foreach (Guid term in userSegment.Terms)
				{
					userSegment2.Terms.Add(term);
				}
			}
			if (userSegment2 != null)
			{
				userSegmentContextCondition.UserSegmentId = userSegment2.Id;
				targetRule.ContextConditions.Add(userSegmentContextCondition);
			}
		}
	}

	internal void OnRuleUpdate(QueryRule rule)
	{
		if (rule == null)
		{
			return;
		}
		Guid id = rule.Id;
		if (_RuleIds.ContainsKey(id))
		{
			_ = _RuleIds[id];
			_RuleIds.Remove(id);
		}
		bool flag = false;
		foreach (KeyValuePair<string, List<QueryRule>> ruleName in _RuleNames)
		{
			for (int i = 0; i < ruleName.Value.Count; i++)
			{
				if (ruleName.Value[i].Id == id)
				{
					ruleName.Value.RemoveAt(i);
					if (ruleName.Value.Count == 0)
					{
						_RuleNames.Remove(ruleName.Key);
					}
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		int num = IndexOf(rule);
		if (num > -1)
		{
			_Rules[num] = rule;
		}
		else
		{
			_Rules.Add(rule);
		}
		_RuleIds.Add(rule.Id, rule);
		AddToRulesByName(rule);
	}

	private void AddToRulesByName(QueryRule rule)
	{
		List<QueryRule> value = null;
		if (!_RuleNames.TryGetValue(rule.DisplayName, out value))
		{
			value = new List<QueryRule>();
			_RuleNames.Add(rule.DisplayName, value);
		}
		value.Add(rule);
	}

	internal void SortByLastModified()
	{
		_Rules.Sort(new LastModifiedComparer());
	}

	internal void SortByCreationDate()
	{
		_Rules.Sort(new CreationDateComparer());
	}

	private void ThrowIfReadOnly()
	{
		DataVerification.ThrowIfReadOnly(IsReadOnly, GetType().Name);
	}
}
