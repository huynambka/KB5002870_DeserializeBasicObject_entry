using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class SpecialCharFilter : DateResultFilter
{
	protected HashSet<char> m_strChars;

	private static bool IsFloat(string str)
	{
		bool flag = false;
		foreach (char c in str)
		{
			if (!char.IsDigit(c))
			{
				if (c != '.')
				{
					return false;
				}
				if (flag)
				{
					return false;
				}
				flag = true;
			}
		}
		return flag;
	}

	internal SpecialCharFilter(string chars)
	{
		m_strChars = new HashSet<char>(chars);
	}

	internal override bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		string text = str.Substring(info.Begin(), info.Length());
		if (IsFloat(text))
		{
			return true;
		}
		string text2 = text;
		foreach (char item in text2)
		{
			if (m_strChars.Contains(item))
			{
				return true;
			}
		}
		return false;
	}
}
