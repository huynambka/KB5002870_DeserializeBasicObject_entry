using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class ResultFeatureExtractor
{
	internal ResultFeatureExtractor()
	{
	}

	internal virtual void CalcFeaturesSingle(List<DateExtractorRuleMatchInfo> infos, List<DateExtractorToken> tokens, int index, string text, List<int> linepos)
	{
	}

	internal virtual void CalcFeatures(List<DateExtractorRuleMatchInfo> infos, List<DateExtractorToken> tokens, string text, List<int> linepos)
	{
		for (int i = 0; i < infos.Count; i++)
		{
			CalcFeaturesSingle(infos, tokens, i, text, linepos);
		}
	}
}
