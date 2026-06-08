using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TodayFilter : DateResultFilter
{
	private ExtractedDate today;

	internal TodayFilter()
	{
		DateTime now = DateTime.Now;
		today.day = (short)now.Day;
		today.month = (short)now.Month;
		today.year = (short)now.Year;
	}

	internal override bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		return ExtractedDate.Compare(info.result.time, today) > 0;
	}
}
