using System;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
internal class RankRule
{
	public ReorderingRuleMatchType matchType;

	public string matchValue;

	public int boost;

	public RankRule()
	{
		matchType = ReorderingRuleMatchType.ResultContainsKeyword;
		matchValue = "";
		boost = 0;
	}

	public RankRule(ReorderingRuleMatchType matchType, string customMatchValue, int customBoost)
	{
		this.matchType = matchType;
		matchValue = customMatchValue;
		boost = customBoost;
	}
}
