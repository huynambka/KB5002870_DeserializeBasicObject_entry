namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class AbsDistFilter : DateResultFilter
{
	protected int m_nMaxDistance;

	internal AbsDistFilter(int dist)
	{
		m_nMaxDistance = dist;
	}

	internal override bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		for (int i = 1; i < info.Tokens.Count; i++)
		{
			if (info.Tokens[i].offset - info.Tokens[i - 1].len - info.Tokens[i - 1].offset > m_nMaxDistance)
			{
				return true;
			}
		}
		return false;
	}
}
