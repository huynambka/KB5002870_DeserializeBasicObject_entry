namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class RelativeDistFilter : DateResultFilter
{
	protected int m_nFactorMult;

	protected int m_nFactorDiv;

	internal RelativeDistFilter(int nFactorMult, int nFactorDiv)
	{
		m_nFactorMult = nFactorMult;
		m_nFactorDiv = nFactorDiv;
	}

	internal override bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		int num = info.Length();
		int num2 = 0;
		for (int i = 0; i < info.Tokens.Count; i++)
		{
			num2 += info.Tokens[i].len;
		}
		return num2 * m_nFactorDiv < num * m_nFactorMult;
	}
}
