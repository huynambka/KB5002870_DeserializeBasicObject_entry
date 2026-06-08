using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class BigNumberRule : DateExtractorRule
{
	internal BigNumberRule()
		: base(new DateExtractorTokenFlag[1] { DateExtractorTokenFlag.TOKEN_BIGNUMBER })
	{
	}

	internal override int Match(string str, List<DateExtractorToken> tokens, int nStart, int nEnd, ref DateExtractorRuleMatchInfo info)
	{
		if (BasicMatch(str, tokens, nStart, nEnd, ref info) == 0)
		{
			return 0;
		}
		int offset = tokens[nStart].offset;
		ExtractedDate d = default(ExtractedDate);
		d.year = short.Parse(str.Substring(offset, 4));
		d.month = short.Parse(str.Substring(offset + 4, 2));
		d.day = short.Parse(str.Substring(offset + 6, 2));
		if (DateExtractorRule.CheckMatchResult(info, d, offset, 8))
		{
			return 1;
		}
		return 0;
	}
}
