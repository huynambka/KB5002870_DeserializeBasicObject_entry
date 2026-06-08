using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Web.Common.Util;

public class UrlOptimizedSearcher : IPiiSearcher
{
	private readonly ILogSanitizationSettings _settings;

	private const string InvalidEndCharacters = "]'\",.;?!\\";

	public UrlOptimizedSearcher(ILogSanitizationSettings settings)
	{
		_settings = settings;
	}

	public List<GenericPiiMatch> GetMatches(string input)
	{
		int start = 0;
		int length = input.Length;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		int matchStart;
		int matchEnd;
		while (FindNextUrlMatch(input, start, length, out matchStart, out matchEnd))
		{
			list.Add(new GenericPiiMatch(matchStart, matchEnd));
			start = matchEnd;
		}
		return list;
	}

	public static bool FindNextUrlMatch(string input, int start, int end, out int matchStart, out int matchEnd)
	{
		matchStart = -1;
		matchEnd = -1;
		checked
		{
			while (start < end)
			{
				int num = input.IndexOf("http", start, end - start, StringComparison.InvariantCultureIgnoreCase);
				if (num == -1)
				{
					return false;
				}
				start = num + 4;
				if (start >= end)
				{
					return false;
				}
				if (input[start] == 's' || input[start] == 'S')
				{
					start++;
					if (start >= end)
					{
						return false;
					}
				}
				if (input[start] == ':' || input[start] == '%' || input[start] == '\\')
				{
					start++;
					if (start >= end)
					{
						return false;
					}
					int num2 = start;
					while (start < end && IsValidMiddleCharacter(input[start]))
					{
						start++;
					}
					if (num2 == start)
					{
						return false;
					}
					start--;
					while (num2 <= start && !IsValidEndCharacter(input[start]))
					{
						start--;
					}
					if (start < num2)
					{
						return false;
					}
					matchStart = num;
					matchEnd = start + 1;
					return true;
				}
			}
			return false;
		}
	}

	private static bool IsValidEndCharacter(char c)
	{
		return !"]'\",.;?!\\".Contains(c);
	}

	private static bool IsValidMiddleCharacter(char c)
	{
		if (!char.IsWhiteSpace(c))
		{
			return c != '"';
		}
		return false;
	}
}
