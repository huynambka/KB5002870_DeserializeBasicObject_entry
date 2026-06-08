using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration;

internal class QueryRuleFactory
{
	public static QueryRule CreateQueryRule(QueryRuleCollection queryRules, string name, string[] synonyms, DateTime startDate, DateTime? endDate, List<BestBetInfo> bestbetsToCreate)
	{
		return queryRules.CreateQueryRule(name, startDate, endDate, active: true);
	}

	public static bool RuleIdentical(QueryRule queryRule, string name, string[] synonyms, DateTime startDate, DateTime? endDate, List<BestBetInfo> bestBetsToCreate, Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBetCollection, string definition)
	{
		DateTime? startDate2 = queryRule.StartDate;
		if (!startDate2.HasValue || startDate2.GetValueOrDefault() != startDate || queryRule.EndDate != endDate)
		{
			return false;
		}
		QueryConditionCollection queryConditions = queryRule.QueryConditions;
		bool flag = false;
		if (queryConditions.Count == 1)
		{
			QueryCondition queryCondition = queryConditions[0];
			if (queryCondition.GetType() == typeof(KeywordCondition))
			{
				KeywordCondition keywordCondition = (KeywordCondition)queryCondition;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				for (int i = 0; i < synonyms.Length; i++)
				{
					dictionary[synonyms[i]] = i;
				}
				int num = 0;
				foreach (string term in keywordCondition.Terms)
				{
					if (!dictionary.TryGetValue(term, out var _))
					{
						return false;
					}
					num++;
				}
				if (num != synonyms.Length)
				{
					return false;
				}
				flag = true;
			}
		}
		if (!flag)
		{
			return false;
		}
		bool result = false;
		int num2 = bestBetsToCreate.Count;
		if (definition != null && definition.Length > 0)
		{
			num2++;
		}
		if (queryRule.AssignBestBetsAction != null)
		{
			BestBetIdCollection bestBetIds = queryRule.AssignBestBetsAction.BestBetIds;
			if (bestBetIds.Count == num2)
			{
				int num3 = 0;
				if (definition != null && definition.Length > 0)
				{
					Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = null;
					Guid id = bestBetIds[num3];
					if (bestBetCollection.Contains(id))
					{
						bestBet = bestBetCollection[id];
					}
					if (bestBet == null)
					{
						return false;
					}
					if (bestBet.Title != synonyms[0] || bestBet.Url == null || bestBet.Description != definition)
					{
						return false;
					}
					num3++;
				}
				foreach (BestBetInfo item in bestBetsToCreate)
				{
					Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet2 = null;
					Guid id2 = bestBetIds[num3];
					if (bestBetCollection.Contains(id2))
					{
						bestBet2 = bestBetCollection[id2];
					}
					if (bestBet2 == null)
					{
						return false;
					}
					if (bestBet2.Title != item.Name || bestBet2.Url != new Uri(item.Url) || bestBet2.Description != item.Description)
					{
						return false;
					}
					num3++;
				}
				result = true;
			}
		}
		return result;
	}

	public static void CreateKeywordCondition(QueryRule queryRule, string[] synonyms)
	{
		QueryConditionCollection queryConditions = queryRule.QueryConditions;
		queryConditions.CreateKeywordCondition(synonyms, createdWithSimpleUI: true);
	}

	public static void CreateSourceContextCondition(QueryRule queryRule, Source source)
	{
		queryRule.CreateSourceContextCondition(source);
	}

	public static void CreateBestBets(QueryRule queryRule, List<BestBetInfo> bestbetsToCreate, Microsoft.Office.Server.Search.Query.Rules.BestBetCollection bestBetCollection, string keywordName, string definition)
	{
		AssignBestBetsAction assignBestBetsAction = (AssignBestBetsAction)queryRule.CreateQueryAction(QueryActionType.AssignBestBet);
		if (definition != null && definition.Length > 0)
		{
			Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet = bestBetCollection.CreateBestBet(keywordName, null, definition, isVisualBestBet: false, deleteIfUnused: true);
			assignBestBetsAction.BestBetIds.Add(bestBet.Id);
		}
		foreach (BestBetInfo item in bestbetsToCreate)
		{
			Uri url = new Uri(item.Url);
			Microsoft.Office.Server.Search.Query.Rules.BestBet bestBet2 = ((!bestBetCollection.Contains(url)) ? bestBetCollection.CreateBestBet(item.Name, new Uri(item.Url), item.Description, isVisualBestBet: false, deleteIfUnused: true) : bestBetCollection[url]);
			assignBestBetsAction.BestBetIds.Add(bestBet2.Id);
		}
	}
}
