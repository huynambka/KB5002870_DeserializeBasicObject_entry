using System;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class RankRule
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

	public override int GetHashCode()
	{
		int hashCode = matchType.GetHashCode();
		hashCode ^= boost.GetHashCode();
		if (matchValue != null)
		{
			hashCode ^= matchValue.GetHashCode();
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is RankRule rankRule))
		{
			return false;
		}
		if (string.Equals(matchValue, rankRule.matchValue, StringComparison.Ordinal) && matchType == rankRule.matchType)
		{
			return boost == rankRule.boost;
		}
		return false;
	}
}
