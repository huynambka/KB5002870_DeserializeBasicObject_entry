using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DateParserTmpResult
{
	internal List<DateExtractorToken> tokens;

	internal List<DateExtractorRuleMatchInfo> infos;

	internal DateParserTmpResult()
	{
		tokens = new List<DateExtractorToken>();
		infos = new List<DateExtractorRuleMatchInfo>();
	}
}
