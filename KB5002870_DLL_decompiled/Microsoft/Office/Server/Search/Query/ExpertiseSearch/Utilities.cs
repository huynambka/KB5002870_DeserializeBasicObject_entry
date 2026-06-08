using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

internal static class Utilities
{
	private static char[] Seperator;

	private static readonly MatchEvaluator RegexMatchEvaluator;

	static Utilities()
	{
		RegexMatchEvaluator = RemoveMatch;
		Seperator = new char[37]
		{
			' ', ',', '.', ':', '-', ';', '&', '_', '[', ']',
			'(', ')', '<', '>', '"', '`', '\'', '/', '\\', '!',
			'?', '{', '}', '#', '$', '%', '*', '+', '=', '@',
			'^', '|', '~', '÷', '\u00ad', '®', '©'
		};
	}

	private static string RemoveMatch(Match s)
	{
		return " ";
	}

	public static string CleanUpString(string rawString)
	{
		if (!string.IsNullOrEmpty(rawString))
		{
			return Regex.Replace(rawString, Constants.ReplacementString, RegexMatchEvaluator);
		}
		return rawString;
	}

	public static string[] Tokenize(string rawString)
	{
		if (string.IsNullOrEmpty(rawString))
		{
			return null;
		}
		return rawString.Split(Seperator, StringSplitOptions.RemoveEmptyEntries);
	}

	public static int CountTokens(string rawString)
	{
		if (string.IsNullOrEmpty(rawString))
		{
			return 0;
		}
		rawString = rawString.Trim();
		int num = 0;
		int num2 = 0;
		int num3 = -1;
		while (num2 < rawString.Length)
		{
			num3 = num2;
			int num4 = rawString.IndexOfAny(Constants.QueryBuilderDelimiter, num2);
			if (num4 == -1)
			{
				num++;
				break;
			}
			if (!string.IsNullOrEmpty(rawString.Substring(num3, num4 - num3)))
			{
				num++;
			}
			num2 = num4 + 1;
		}
		return num;
	}

	public static bool CanPerformFeedbackQuery(double occurrencePercentage, string language, ref HashSet<int> docIdContainer, HashSet<int> termDocIds)
	{
		string value = language;
		if (string.IsNullOrEmpty(value))
		{
			value = "en";
		}
		if (occurrencePercentage == 0.0 || occurrencePercentage >= Constants.NameTermOccurrenceThreshold)
		{
			return false;
		}
		if (termDocIds != null && termDocIds.Count > 0)
		{
			if (docIdContainer == null)
			{
				docIdContainer = new HashSet<int>();
			}
			foreach (int termDocId in termDocIds)
			{
				if (docIdContainer.Contains(termDocId))
				{
					return false;
				}
				docIdContainer.Add(termDocId);
			}
		}
		return true;
	}
}
