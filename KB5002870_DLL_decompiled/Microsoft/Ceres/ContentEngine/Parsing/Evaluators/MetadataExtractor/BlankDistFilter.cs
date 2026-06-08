namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class BlankDistFilter : DateResultFilter
{
	private int len;

	internal BlankDistFilter(int l)
	{
		len = l;
	}

	private static int BlankDist(string str, int offset, int len)
	{
		int num = 0;
		for (int i = offset; i < len; i++)
		{
			if (char.IsWhiteSpace(str, i))
			{
				num++;
			}
		}
		return num;
	}

	internal override bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		for (int i = 1; i < info.Tokens.Count; i++)
		{
			if (BlankDist(str, info.Tokens[i - 1].len + info.Tokens[i - 1].offset, info.Tokens[i].offset) > len)
			{
				return true;
			}
		}
		return false;
	}
}
