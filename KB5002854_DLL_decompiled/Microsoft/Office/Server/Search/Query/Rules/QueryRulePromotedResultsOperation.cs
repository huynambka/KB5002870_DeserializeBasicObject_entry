using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.REST;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRulePromotedResultsOperation
{
	internal static PromotedResultsOperationsResult GetPromotedResultQueryRulesFromDb(SearchObjectOwner searchObjectOwner, QueryRuleDatabaseManager queryRuleDatabaseManager, int askedOffset, int askedNumberOfRulesInResult)
	{
		int num = 0;
		int num2 = -1;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		SearchObjectFilter searchObjectFilter = new SearchObjectFilter(searchObjectOwner);
		searchObjectFilter.IncludeHigherLevel = false;
		searchObjectFilter.IncludeLowerLevels = false;
		SearchObjectFilter searchObjectFilter2 = searchObjectFilter;
		PromotedResultsOperationsResult promotedResultsOperationsResult = new PromotedResultsOperationsResult();
		promotedResultsOperationsResult.Result = null;
		PromotedResultsOperationsResult promotedResultsOperationsResult2 = promotedResultsOperationsResult;
		SearchObjectOwnerResult searchObjectOwnerResult = new SearchObjectOwnerResult();
		searchObjectOwnerResult.TenantId = searchObjectFilter2.Owner.SPSiteSubscriptionId.ToString();
		searchObjectOwnerResult.SiteCollectionId = searchObjectFilter2.Owner.SPSiteId.ToString();
		searchObjectOwnerResult.SiteId = searchObjectFilter2.Owner.SPWebId.ToString();
		SearchObjectOwnerResult searchObjectOwner2 = searchObjectOwnerResult;
		promotedResultsOperationsResult2.SearchObjectOwner = searchObjectOwner2;
		QueryRuleCollection queryRules = queryRuleDatabaseManager.GetQueryRules(searchObjectFilter2);
		int count = queryRules.Count;
		foreach (QueryRule item3 in queryRules)
		{
			if (item3.IsSystem)
			{
				continue;
			}
			if (promotedResultsOperationsResult2.Result == null)
			{
				promotedResultsOperationsResult2.Result = new List<PromotedResultQueryRule>();
			}
			if (num >= askedNumberOfRulesInResult)
			{
				break;
			}
			num2++;
			if (askedOffset > num2)
			{
				continue;
			}
			PromotedResultQueryRule promotedResultQueryRule = new PromotedResultQueryRule();
			promotedResultQueryRule.ContextConditions = null;
			promotedResultQueryRule.PromotedResults = null;
			promotedResultQueryRule.QueryConditions = null;
			PromotedResultQueryRule promotedResultQueryRule2 = promotedResultQueryRule;
			num++;
			promotedResultQueryRule2.DisplayName = item3.DisplayName;
			promotedResultQueryRule2.Contact = item3.Contact;
			if (item3.StartDate.HasValue)
			{
				promotedResultQueryRule2.StartDate = item3.StartDate.Value;
			}
			if (item3.EndDate.HasValue)
			{
				promotedResultQueryRule2.EndDate = item3.EndDate.Value;
			}
			if (item3.ReviewDate.HasValue)
			{
				promotedResultQueryRule2.ReviewDate = item3.ReviewDate.Value;
			}
			promotedResultQueryRule2.CreationDate = item3.CreationDate;
			promotedResultQueryRule2.LastModifiedDate = item3.LastModified;
			promotedResultQueryRule2.IsPromotedResultsOnly = item3.IsBestBetOnly;
			foreach (ContextCondition contextCondition2 in item3.ContextConditions)
			{
				if (promotedResultQueryRule2.ContextConditions == null)
				{
					promotedResultQueryRule2.ContextConditions = new List<Microsoft.Office.Server.Search.REST.ContextCondition>();
				}
				Microsoft.Office.Server.Search.REST.ContextCondition contextCondition = new Microsoft.Office.Server.Search.REST.ContextCondition();
				contextCondition.ContextConditionType = contextCondition2.Type.ToString();
				contextCondition.SourceId = contextCondition2.Id;
				Microsoft.Office.Server.Search.REST.ContextCondition item = contextCondition;
				promotedResultQueryRule2.ContextConditions.Add(item);
			}
			foreach (QueryCondition queryCondition3 in item3.QueryConditions)
			{
				if (promotedResultQueryRule2.QueryConditions == null)
				{
					promotedResultQueryRule2.QueryConditions = new List<Microsoft.Office.Server.Search.REST.QueryCondition>();
				}
				Microsoft.Office.Server.Search.REST.QueryCondition queryCondition = new Microsoft.Office.Server.Search.REST.QueryCondition();
				queryCondition.QueryConditionType = queryCondition3.Type.ToString();
				queryCondition.MatchingOptions = queryCondition3.MatchingOptions.ToString();
				queryCondition.SubjectTermsOrigin = queryCondition3.SubjectTermsOrigin.ToString();
				queryCondition.LCID = queryCondition3.Parent.DefaultLanguageLCID;
				queryCondition.Terms = new List<string>();
				Microsoft.Office.Server.Search.REST.QueryCondition queryCondition2 = queryCondition;
				QueryConditionSummaryVisitor queryConditionSummaryVisitor = new QueryConditionSummaryVisitor(item3.QueryConditions);
				foreach (QueryConditionSummary summary in queryConditionSummaryVisitor.Summaries)
				{
					queryCondition2.Terms.Add(summary.Summary);
				}
				promotedResultQueryRule2.QueryConditions.Add(queryCondition2);
			}
			if (item3.AssignBestBetsAction != null && item3.AssignBestBetsAction.BestBetIds != null)
			{
				foreach (BestBet bestBetsFromId in item3.AssignBestBetsAction.BestBetIds.GetBestBetsFromIds())
				{
					if (promotedResultQueryRule2.PromotedResults == null)
					{
						promotedResultQueryRule2.PromotedResults = new List<PromotedResult>();
					}
					PromotedResult promotedResult = new PromotedResult();
					promotedResult.Title = ((bestBetsFromId.Title != null) ? bestBetsFromId.Title : null);
					promotedResult.Description = ((bestBetsFromId.Description != null) ? bestBetsFromId.Description : null);
					promotedResult.Url = ((bestBetsFromId.Url != null) ? bestBetsFromId.Url.ToString() : null);
					promotedResult.LastModifiedTime = bestBetsFromId.LastModified;
					promotedResult.IsVisual = bestBetsFromId.IsVisualBestBet;
					PromotedResult item2 = promotedResult;
					promotedResultQueryRule2.PromotedResults.Add(item2);
				}
			}
			promotedResultsOperationsResult2.Result.Add(promotedResultQueryRule2);
		}
		stopwatch.Stop();
		ULS.SendTraceTag(19989784u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "QueryRulePromotedResultsOperation:GetPromotedResultQueryRulesFromDb FILTER: siteSubscriptionId:{0}, siteId:{1}, level:{2}, rules in db:{3}, asked offset:{4}, asked rules:{5}, rules returned:{6}, elapsed time:{7}", searchObjectFilter2.Owner.SPSiteSubscriptionId, searchObjectFilter2.Owner.SPSiteId, searchObjectFilter2.Owner.Level, count, askedOffset, askedNumberOfRulesInResult, num, stopwatch.ElapsedMilliseconds);
		return promotedResultsOperationsResult2;
	}
}
