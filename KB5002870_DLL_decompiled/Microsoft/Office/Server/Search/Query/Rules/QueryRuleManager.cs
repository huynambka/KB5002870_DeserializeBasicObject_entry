using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryRuleManager
{
	private const int QueryRuleBatchSize = 100;

	private const int ExtendedQueryRuleBatchSize = 2000;

	private const int QueryRuleGroupsBatchSize = 20;

	private static readonly Guid ExtendedQueryRuleBatchSizeKillswitch = new Guid("4F37B557-8AD9-43CE-BE92-61F651895B19");

	internal IQueryRuleOperations QueryRuleOperationsManager { get; set; }

	private bool IsNetworkCall { get; set; }

	public QueryRuleManager(SearchServiceApplicationProxy searchProxy)
	{
		QueryRuleOperationsManager = searchProxy;
		IsNetworkCall = true;
	}

	public QueryRuleManager(SearchServiceApplication searchApplication)
	{
		QueryRuleOperationsManager = new QueryRuleDatabaseManager(searchApplication);
		IsNetworkCall = false;
	}

	public QueryRuleCollection GetQueryRules(SearchObjectFilter filter)
	{
		EnsureCanRead(filter.Owner, throwException: true);
		QueryRuleCollection queryRulesInternal = GetQueryRulesInternal(filter);
		if (!queryRulesInternal.IsReadOnly)
		{
			queryRulesInternal.Owner.GetContextFrom(filter.Owner);
			foreach (QueryRule item in queryRulesInternal)
			{
				item.Consumer.GetContextFrom(filter.Owner);
				item.Owner.GetContextFrom(filter.Owner);
				item.Parent = queryRulesInternal;
			}
		}
		return queryRulesInternal;
	}

	public QueryRuleGroupCollection GetQueryRuleGroups(SearchObjectFilter filter)
	{
		EnsureCanRead(filter.Owner, throwException: true);
		QueryRuleGroupCollection queryRuleGroupsInternal = GetQueryRuleGroupsInternal(filter);
		if (!queryRuleGroupsInternal.IsReadOnly)
		{
			queryRuleGroupsInternal.Owner.GetContextFrom(filter.Owner);
			foreach (QueryRuleGroup item in queryRuleGroupsInternal)
			{
				item.Consumer.GetContextFrom(filter.Owner);
				item.Owner.GetContextFrom(filter.Owner);
			}
		}
		return queryRuleGroupsInternal;
	}

	public IEnumerable<string> GetExistingResultTableTypes(SearchObjectFilter filter)
	{
		EnsureCanRead(filter.Owner, throwException: true);
		return QueryRuleOperationsManager.GetExistingResultTableTypes(filter);
	}

	public BestBetCollection GetBestBets(SearchObjectFilter filter)
	{
		EnsureCanRead(filter.Owner, throwException: true);
		BestBetCollection bestBets = QueryRuleOperationsManager.GetBestBets(filter);
		bestBets.Owner.GetContextFrom(filter.Owner);
		foreach (BestBet item in bestBets)
		{
			item.Consumer.GetContextFrom(filter.Owner);
			item.Owner.GetContextFrom(filter.Owner);
			item.Parent = bestBets;
		}
		return bestBets;
	}

	public UserSegmentCollection GetUserSegments(SearchObjectFilter filter)
	{
		EnsureCanRead(filter.Owner, throwException: true);
		UserSegmentCollection userSegments = QueryRuleOperationsManager.GetUserSegments(filter);
		userSegments.Owner.GetContextFrom(filter.Owner);
		foreach (UserSegment item in userSegments)
		{
			item.Consumer.GetContextFrom(filter.Owner);
			item.Owner.GetContextFrom(filter.Owner);
			item.Parent = userSegments;
		}
		return userSegments;
	}

	private bool EnsureCanRead(SearchObjectOwner owner, bool throwException)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchObjectAccessChecker searchObjectAccessChecker = new SearchObjectAccessChecker();
		return searchObjectAccessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException);
	}

	private QueryRuleGroupCollection GetQueryRuleGroupsInternal(SearchObjectFilter filter)
	{
		if (!IsNetworkCall)
		{
			return QueryRuleOperationsManager.GetQueryRuleGroups(filter);
		}
		int start = 0;
		int totalRuleGroups = 0;
		QueryRuleGroupCollection queryRuleGroupsBatched = QueryRuleOperationsManager.GetQueryRuleGroupsBatched(filter, 20, start, out totalRuleGroups);
		QueryRuleGroupCollection queryRuleGroupCollection = queryRuleGroupsBatched;
		while (queryRuleGroupCollection.Count < totalRuleGroups)
		{
			start = queryRuleGroupCollection.Count;
			queryRuleGroupsBatched = QueryRuleOperationsManager.GetQueryRuleGroupsBatched(filter, 20, start, out totalRuleGroups);
			if (queryRuleGroupsBatched == null)
			{
				break;
			}
			foreach (QueryRuleGroup item in queryRuleGroupsBatched)
			{
				queryRuleGroupCollection.AddInternal(item);
			}
		}
		queryRuleGroupCollection.SortByLastModified();
		return queryRuleGroupCollection;
	}

	private QueryRuleCollection GetQueryRulesInternal(SearchObjectFilter filter)
	{
		if (!IsNetworkCall)
		{
			return QueryRuleOperationsManager.GetQueryRules(filter);
		}
		int start = 0;
		int totalRules = 0;
		int batchSize = ((!SPKillSwitch.IsActivated(ExtendedQueryRuleBatchSizeKillswitch, "2/7/2018", "ExtendedQueryRuleBatchSizeKillswitch")) ? 2000 : 100);
		QueryRuleCollection queryRulesBatched = QueryRuleOperationsManager.GetQueryRulesBatched(filter, batchSize, start, out totalRules);
		QueryRuleCollection queryRuleCollection = queryRulesBatched;
		while (queryRuleCollection.Count < totalRules)
		{
			start = queryRuleCollection.Count;
			queryRulesBatched = QueryRuleOperationsManager.GetQueryRulesBatched(filter, batchSize, start, out totalRules);
			if (queryRulesBatched == null)
			{
				break;
			}
			foreach (QueryRule item in queryRulesBatched)
			{
				queryRuleCollection.AddInternal(item);
			}
		}
		queryRuleCollection.SortByLastModified();
		return queryRuleCollection;
	}
}
