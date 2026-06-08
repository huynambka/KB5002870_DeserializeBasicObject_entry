using System.Text;

namespace Microsoft.Ceres.NlpBase.Dictionaries.Util;

internal static class StringUtils
{
	internal static string RemoveDuplicateSpaces(string source)
	{
		if (source == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(source.Length);
		int num = 0;
		foreach (char c in source)
		{
			num = (char.IsWhiteSpace(c) ? (num + 1) : 0);
			if (num <= 1)
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
