using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DateExtractorRuleMatchInfo
{
	internal DateExtractorRule rule;

	private List<DateExtractorToken> tokens;

	internal int tokenid;

	private List<DateExtractorFeature> features;

	private List<int> normalFeatures;

	internal ExtractedDateResult result;

	internal double modelvalue;

	internal List<DateExtractorToken> Tokens => tokens;

	internal List<DateExtractorFeature> Features => features;

	internal List<int> NormalFeatures
	{
		get
		{
			return normalFeatures;
		}
		set
		{
			normalFeatures = value;
		}
	}

	internal DateExtractorRuleMatchInfo()
	{
		tokens = new List<DateExtractorToken>();
		features = new List<DateExtractorFeature>();
	}

	internal int Length()
	{
		return result.len;
	}

	internal int LineNumber()
	{
		return tokens[0].linenumber;
	}

	internal int Begin()
	{
		return result.offset;
	}
}
