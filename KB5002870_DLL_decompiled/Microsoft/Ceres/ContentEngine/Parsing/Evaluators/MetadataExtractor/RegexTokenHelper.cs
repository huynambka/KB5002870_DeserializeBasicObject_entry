using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal static class RegexTokenHelper
{
	internal static string MergeRegex(IEnumerable<string> sl)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string item in sl)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append("|");
			}
			stringBuilder.Append(Regex.Escape(item));
		}
		return stringBuilder.ToString();
	}
}
