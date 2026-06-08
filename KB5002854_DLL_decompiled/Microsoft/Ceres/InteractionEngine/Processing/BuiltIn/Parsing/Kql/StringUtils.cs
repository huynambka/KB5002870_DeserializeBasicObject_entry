using System.Collections.Generic;
using System.Text;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public sealed class StringUtils
{
	private static HashSet<char> DoubleQuotes = new HashSet<char>
	{
		'"', '«', '»', '“', '”', '„', '‟', '❝', '❞', '《',
		'》', '「', '」', '『', '』', '〝', '〞', '〟', '＂'
	};

	public static string Unescape(string str)
	{
		StringBuilder stringBuilder = new StringBuilder(str.Length);
		for (int i = 0; i < str.Length; i++)
		{
			char c = str[i];
			if (IsDoubleQuote(c))
			{
				char value = c;
				i++;
				if (i < str.Length)
				{
					c = str[i];
					if (IsDoubleQuote(c))
					{
						stringBuilder.Append(c);
						continue;
					}
					stringBuilder.Append(value);
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsDoubleQuote(char c)
	{
		return DoubleQuotes.Contains(c);
	}
}
