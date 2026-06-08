using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class QueryConditionSummaryVisitor : QueryConditionVisitor
{
	public List<QueryConditionSummary> Summaries { get; private set; }

	public QueryConditionSummaryVisitor(QueryConditionCollection conditions)
	{
		Summaries = new List<QueryConditionSummary>();
		foreach (QueryCondition condition in conditions)
		{
			condition.Accept(this);
		}
	}

	public override void Visit(KeywordCondition condition)
	{
		if (condition.Terms == null || condition.Terms.Count() <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
		bool flag = !condition.CreatedWithSimpleUI;
		int num = 0;
		foreach (string term in condition.Terms)
		{
			if (!string.IsNullOrEmpty(term))
			{
				stringBuilder.Append(string.Format("{0}{1}", (num == 0) ? string.Empty : "; ", term));
				num++;
			}
		}
		if (flag)
		{
			queryConditionSummary.Summary = string.Format(StringResourceManager.GetString(LocStringId.ListQueryRules_KeywordsPrefix_Text), stringBuilder.ToString());
			queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_AdvancedQueryMatch_Text);
		}
		else if (condition.MatchingOptions == MatchingOptions.FullQuery)
		{
			queryConditionSummary.Summary = stringBuilder.ToString();
			queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesKeywordExactly_Text);
		}
		else if (condition.MatchingOptions == (MatchingOptions.FullQuery | MatchingOptions.ProperPrefix | MatchingOptions.ProperSuffix))
		{
			queryConditionSummary.Summary = stringBuilder.ToString();
			queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesKeywordAtStartOrEnd_Text);
		}
		else
		{
			queryConditionSummary.Summary = string.Format(StringResourceManager.GetString(LocStringId.ListQueryRules_KeywordsPrefix_Text), stringBuilder.ToString());
			queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesActionTerm_Text);
		}
		queryConditionSummary.Id = condition.Id;
		if (!string.IsNullOrEmpty(queryConditionSummary.Summary))
		{
			queryConditionSummary.Summary = queryConditionSummary.Summary;
			Summaries.Add(queryConditionSummary);
		}
	}

	public override void Visit(PeopleNameCondition condition)
	{
		QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
		queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesDictionary_Text);
		queryConditionSummary.Summary = StringResourceManager.GetString(LocStringId.ListQueryRules_PeopleDictionaryName_Text);
		queryConditionSummary.Id = condition.Id;
		Summaries.Add(queryConditionSummary);
	}

	public override void Visit(CommonQueryCondition condition)
	{
		QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
		queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_CommonlyQueriedInSource_Text);
		queryConditionSummary.Summary = condition.SourceName;
		queryConditionSummary.Id = condition.Id;
		Summaries.Add(queryConditionSummary);
	}

	public override void Visit(RegularExpressionCondition condition)
	{
		if (!string.IsNullOrEmpty(condition.Pattern))
		{
			QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
			queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_AdvancedQueryMatch_Text);
			queryConditionSummary.Summary = string.Format(StringResourceManager.GetString(LocStringId.ListQueryRules_RegexPrefix_Text), condition.Pattern);
			queryConditionSummary.Id = condition.Id;
			Summaries.Add(queryConditionSummary);
		}
	}

	public override void Visit(CommonlyClickedPropertyCondition condition)
	{
		if (condition.PropertyValues == null || condition.PropertyValues.Count() <= 0 || string.IsNullOrEmpty(condition.PropertyName))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
		queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_CommonlyClickedResults_Text);
		ISearchSiteAdministrationServiceApplication searchApp = condition.Parent.Manager as ISearchSiteAdministrationServiceApplication;
		ResultItemTypeManager resultItemTypeManager = new ResultItemTypeManager(searchApp);
		ICollection<ResultItemType> resultItemTypes = resultItemTypeManager.GetResultItemTypes(condition.Parent.Consumer, includeHigherLevel: true);
		int num = 0;
		foreach (string propertyValue in condition.PropertyValues)
		{
			if (string.IsNullOrEmpty(propertyValue))
			{
				continue;
			}
			string arg = propertyValue;
			if (condition.PropertyName.Equals("ResultItemType", StringComparison.OrdinalIgnoreCase))
			{
				arg = StringResourceManager.GetString(LocStringId.EditQueryRule_ResultTypeMissingError);
				Guid g = new Guid(propertyValue);
				foreach (ResultItemType item in resultItemTypes)
				{
					if (item.InternalID.Equals(g))
					{
						arg = item.Name;
						break;
					}
				}
			}
			stringBuilder.Append(string.Format("{0}{1}", (num == 0) ? string.Empty : ";", arg));
			num++;
		}
		queryConditionSummary.Summary = stringBuilder.ToString();
		queryConditionSummary.Id = condition.Id;
		if (!string.IsNullOrEmpty(queryConditionSummary.Summary))
		{
			string text = condition.PropertyName;
			if (text.Equals("ResultItemType", StringComparison.OrdinalIgnoreCase))
			{
				text = StringResourceManager.GetString(LocStringId.QueryRules_ResultType_Text);
			}
			queryConditionSummary.Summary = $"{text}: {queryConditionSummary.Summary}";
			Summaries.Add(queryConditionSummary);
		}
	}

	public override void Visit(TaxonomyDictionaryCondition condition)
	{
		if (!string.IsNullOrEmpty(condition.DisplayName))
		{
			QueryConditionSummary queryConditionSummary = new QueryConditionSummary();
			if (!condition.CreatedWithSimpleUI)
			{
				queryConditionSummary.Summary = string.Format(StringResourceManager.GetString(LocStringId.ListQueryRules_DictionaryPrefix_Text), condition.DisplayName);
				queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_AdvancedQueryMatch_Text);
			}
			else if (condition.MatchingOptions == MatchingOptions.FullQuery)
			{
				queryConditionSummary.Summary = condition.DisplayName;
				queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesDictionaryExactly_Text);
			}
			else if (condition.MatchingOptions == (MatchingOptions.FullQuery | MatchingOptions.ProperPrefix | MatchingOptions.ProperSuffix))
			{
				queryConditionSummary.Summary = condition.DisplayName;
				queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesDictionaryAtStartOrEnd_Text);
			}
			else
			{
				queryConditionSummary.Summary = string.Format(StringResourceManager.GetString(LocStringId.ListQueryRules_DictionaryPrefix_Text), condition.DisplayName);
				queryConditionSummary.Heading = StringResourceManager.GetString(LocStringId.QueryRules_MatchesActionTerm_Text);
			}
			queryConditionSummary.Id = condition.Id;
			Summaries.Add(queryConditionSummary);
		}
	}
}
