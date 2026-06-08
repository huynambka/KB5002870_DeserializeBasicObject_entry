using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class PatternCondition
{
	private struct PreprocessMap
	{
		internal char match;

		internal string replacement;

		internal PreprocessMap(char m, string r)
		{
			match = m;
			replacement = r;
		}
	}

	private static readonly string[] SupportedCategories = new string[1] { "L" };

	private static readonly PreprocessMap[] c_map = new PreprocessMap[8]
	{
		new PreprocessMap('c', "\\p{_xmlC}"),
		new PreprocessMap('C', "\\P{_xmlC}"),
		new PreprocessMap('d', "\\p{_xmlD}"),
		new PreprocessMap('D', "\\P{_xmlD}"),
		new PreprocessMap('i', "\\p{_xmlI}"),
		new PreprocessMap('I', "\\P{_xmlI}"),
		new PreprocessMap('w', "\\p{_xmlW}"),
		new PreprocessMap('W', "\\P{_xmlW}")
	};

	private static string PreprocessPattern(string pattern)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("^");
		char[] array = pattern.ToCharArray();
		int length = pattern.Length;
		int num = 0;
		for (int i = 0; i < length - 2; i++)
		{
			if (array[i] != '\\')
			{
				continue;
			}
			if (array[i + 1] == '\\')
			{
				i++;
				continue;
			}
			char c = array[i + 1];
			for (int j = 0; j < c_map.Length; j++)
			{
				if (c_map[j].match == c)
				{
					if (num < i)
					{
						stringBuilder.Append(array, num, i - num);
					}
					stringBuilder.Append(c_map[j].replacement);
					i++;
					num = i + 1;
					break;
				}
			}
		}
		if (num < length)
		{
			stringBuilder.Append(array, num, length - num);
		}
		stringBuilder.Append("$");
		return stringBuilder.ToString();
	}

	internal static bool IsSupportedOnClient(string pattern)
	{
		for (int i = 0; i < pattern.Length; i++)
		{
			if (pattern[i] != '\\')
			{
				continue;
			}
			i++;
			if (i >= pattern.Length || (pattern[i] != 'p' && pattern[i] != 'P'))
			{
				continue;
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			for (i += 2; i < pattern.Length && pattern[i] != '}'; i++)
			{
				stringBuilder.Append(pattern[i]);
			}
			string text = stringBuilder.ToString();
			string[] supportedCategories = SupportedCategories;
			foreach (string text2 in supportedCategories)
			{
				if (text == text2)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	internal static bool IsMatch(string value, string pattern)
	{
		bool result = false;
		RegexEvaluation regexEvaluation = new RegexEvaluation();
		regexEvaluation.input = value;
		regexEvaluation.pattern = PreprocessPattern(pattern);
		if (value.Length == 0)
		{
			RunRegex(regexEvaluation);
			result = regexEvaluation.isMatch;
		}
		else
		{
			int millisecondsTimeout = 1000;
			ParameterizedThreadStart start = RunRegex;
			Thread thread = new Thread(start);
			thread.Start(regexEvaluation);
			if (thread.Join(millisecondsTimeout))
			{
				result = regexEvaluation.isMatch;
			}
			else
			{
				ULS.SendTraceTag(1070493u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "Timed out evaluating regular expression '{0}'.", regexEvaluation.pattern);
				thread.Abort();
			}
		}
		return result;
	}

	internal static void RunRegex(object eval)
	{
		if (eval is RegexEvaluation regexEvaluation)
		{
			regexEvaluation.isMatch = Regex.IsMatch(regexEvaluation.input, regexEvaluation.pattern, RegexOptions.None);
		}
	}
}
