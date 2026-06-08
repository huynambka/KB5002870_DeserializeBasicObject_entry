using System.Collections.Generic;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Query.Pipeline.RuleEvaluation;

internal class KeywordLookupBuilder : QueryConditionVisitor
{
	private KeywordLookup keywordLookup;

	private Dictionary<int, StringNormalizer> normalizersByLCID;

	public KeywordLookupBuilder()
	{
		keywordLookup = new KeywordLookup();
		normalizersByLCID = new Dictionary<int, StringNormalizer>();
	}

	public override void Visit(KeywordCondition condition)
	{
		StringNormalizer value = null;
		if (!normalizersByLCID.TryGetValue(condition.LCID, out value))
		{
			value = new StringNormalizer(condition.LCID);
			normalizersByLCID.Add(condition.LCID, value);
		}
		foreach (string term in condition.Terms)
		{
			keywordLookup.Add(value.Normalize(term), condition);
		}
	}

	public KeywordLookup GetLookup()
	{
		return keywordLookup;
	}
}
