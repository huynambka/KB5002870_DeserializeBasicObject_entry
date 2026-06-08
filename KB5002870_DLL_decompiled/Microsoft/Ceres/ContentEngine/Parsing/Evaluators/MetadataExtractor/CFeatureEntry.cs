using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class CFeatureEntry
{
	private Regex begin;

	private Regex end;

	private Regex exact;

	private static string MergeStrings(string[] s)
	{
		if (s.Length == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('(');
		foreach (string str in s)
		{
			stringBuilder.Append(Regex.Escape(str));
			stringBuilder.Append('|');
		}
		stringBuilder.Length--;
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	public CFeatureEntry(string[] s)
	{
		if (s.Length > 0)
		{
			string text = MergeStrings(s);
			begin = new Regex("\\A" + text, RegexOptions.IgnoreCase);
			end = new Regex(text + "\\Z", RegexOptions.IgnoreCase);
			exact = new Regex("\\A" + text + "\\Z", RegexOptions.IgnoreCase);
		}
		else
		{
			begin = null;
			end = null;
			exact = null;
		}
	}

	public bool MatchAnyWhere(string text, List<Tuple<int, int>> words)
	{
		if (begin != null)
		{
			foreach (Tuple<int, int> word in words)
			{
				if (MatchBegin(text.Substring(word.Item1)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool MatchBegin(string text)
	{
		if (begin != null)
		{
			return begin.Match(text).Success;
		}
		return false;
	}

	public bool MatchEnd(string text)
	{
		if (end != null)
		{
			return end.Match(text).Success;
		}
		return false;
	}

	public bool MatchExact(string text)
	{
		if (exact != null)
		{
			return exact.Match(text).Success;
		}
		return false;
	}
}
