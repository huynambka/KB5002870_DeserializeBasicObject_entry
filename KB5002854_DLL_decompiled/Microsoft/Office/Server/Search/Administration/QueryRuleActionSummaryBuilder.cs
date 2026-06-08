using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class QueryRuleActionSummaryBuilder
{
	private QueryRule QueryRule { get; set; }

	private IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> BestBets { get; set; }

	public string ChangeQueryActionSummary { get; private set; }

	public string CreateRankedResultBlockActionSummary { get; private set; }

	public string CreateAlwaysShowResultBlockActionSummary { get; private set; }

	public Dictionary<Guid, string> CreateRankedResultBlockActionTitles { get; private set; }

	public Dictionary<Guid, string> CreateAlwaysShowResultBlockActionTitles { get; private set; }

	public string AssignBestBetActionSummary { get; private set; }

	public string ChangeQueryActionHeading => StringResourceManager.GetString(LocStringId.QueryRules_ChangedQuery_Text);

	public string CreateRankedResultBlockActionHeading => StringResourceManager.GetString(LocStringId.QueryRules_ResultBlocksRanked_Text);

	public string CreateAlwaysShownResultBlockActionHeading => StringResourceManager.GetString(LocStringId.QueryRules_ResultBlocksAlways_Text);

	public string AssignBestBetActionHeading => StringResourceManager.GetString(LocStringId.QueryRules_BestBets_Text);

	public QueryRuleActionSummaryBuilder(QueryRule rule, IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> bestBetCollection)
	{
		DataVerification.ThrowIfNull(rule, "rule");
		QueryRule = rule;
		BestBets = bestBetCollection;
		Initialize();
	}

	private void Initialize()
	{
		InitializeAssignBestBetActionSummary();
		InitializeCreateResultBlockActionSummary();
		InitializeChangeQueryActionSummary();
	}

	private void InitializeChangeQueryActionSummary()
	{
		if (QueryRule.ChangeQueryAction == null || QueryRule.ChangeQueryAction.QueryTransform == null)
		{
			ChangeQueryActionSummary = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(QueryRule.ChangeQueryAction.QueryTransform.QueryTemplate ?? string.Empty);
		ChangeQueryActionSummary = stringBuilder.ToString();
	}

	private void InitializeCreateResultBlockActionSummary()
	{
		int language = (int)SPContext.Current.Web.Language;
		IEnumerable<CreateResultBlockAction> enumerable = QueryRule.CreateResultBlockActions.Where((CreateResultBlockAction action) => !action.AlwaysShow);
		CreateRankedResultBlockActionTitles = enumerable.ToDictionary((CreateResultBlockAction x) => x.Id, (CreateResultBlockAction x) => x.ResultTitle.DefaultLanguageString);
		if (enumerable != null && enumerable.Count() > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			string text = ";";
			foreach (CreateResultBlockAction item in enumerable)
			{
				stringBuilder.Append($"{((num == 0) ? string.Empty : text)}{(item.ResultTitle.ContainsLCID(language) ? item.ResultTitle[language] : item.ResultTitle.DefaultLanguageString)}");
				num++;
			}
			CreateRankedResultBlockActionSummary = stringBuilder.ToString();
		}
		else
		{
			CreateRankedResultBlockActionSummary = string.Empty;
		}
		IEnumerable<CreateResultBlockAction> enumerable2 = QueryRule.CreateResultBlockActions.Where((CreateResultBlockAction action) => action.AlwaysShow);
		CreateAlwaysShowResultBlockActionTitles = enumerable2.ToDictionary((CreateResultBlockAction x) => x.Id, (CreateResultBlockAction x) => x.ResultTitle.DefaultLanguageString);
		if (enumerable2 != null && enumerable2.Count() > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			int num2 = 0;
			string text2 = ";";
			foreach (CreateResultBlockAction item2 in enumerable2)
			{
				stringBuilder2.Append($"{((num2 == 0) ? string.Empty : text2)}{(item2.ResultTitle.ContainsLCID(language) ? item2.ResultTitle[language] : item2.ResultTitle.DefaultLanguageString)}");
				num2++;
			}
			CreateAlwaysShowResultBlockActionSummary = stringBuilder2.ToString();
		}
		else
		{
			CreateAlwaysShowResultBlockActionSummary = string.Empty;
		}
	}

	private void InitializeAssignBestBetActionSummary()
	{
		if (QueryRule.AssignBestBetsAction == null || QueryRule.AssignBestBetsAction.BestBetIds.Count <= 0 || BestBets == null || BestBets.Count() <= 0)
		{
			AssignBestBetActionSummary = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		string text = ";";
		IEnumerable<Microsoft.Office.Server.Search.Query.Rules.BestBet> enumerable = BestBets.Where((Microsoft.Office.Server.Search.Query.Rules.BestBet bb) => QueryRule.AssignBestBetsAction.BestBetIds.Contains(bb.Id));
		foreach (Microsoft.Office.Server.Search.Query.Rules.BestBet item in enumerable)
		{
			stringBuilder.Append($"{((num == 0) ? string.Empty : text)}{item.Title}");
			num++;
		}
		AssignBestBetActionSummary = stringBuilder.ToString();
	}
}
