using System;

namespace Microsoft.Ceres.NlpBase.WordBreaker;

public static class WildCardSearch
{
	public static bool IsWildCard(string stringNodeText, long tokenStart, long tokenEnd)
	{
		try
		{
			int index = (int)tokenEnd;
			return stringNodeText != null && tokenEnd > 0 && stringNodeText.Length > tokenEnd && IsWildCardCharacter(stringNodeText[index]);
		}
		catch (OverflowException)
		{
			return false;
		}
	}

	public static bool IsWildCardCharacter(char c)
	{
		if (c != '*')
		{
			return c == '＊';
		}
		return true;
	}
}
