using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class MiscFeatureExtractor : ResultFeatureExtractor
{
	internal MiscFeatureExtractor()
	{
	}

	internal override void CalcFeatures(List<DateExtractorRuleMatchInfo> infos, List<DateExtractorToken> tokens, string text, List<int> linepos)
	{
		List<int> list = new List<int>();
		int totalword = CalcWordCount(text, linepos, list);
		for (int i = 0; i < infos.Count; i++)
		{
			CheckCandidate(infos, i);
			CheckSurText(infos, i, text, linepos, list, totalword);
		}
	}

	private static int WordCount(string text, int offset, int len)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < len; i++)
		{
			if (char.IsWhiteSpace(text[offset + i]))
			{
				flag = false;
			}
			else if (!flag)
			{
				flag = true;
				num++;
			}
		}
		return num;
	}

	private static int CapitaWordCount(string text, int offset, int len)
	{
		int num = 0;
		bool flag = false;
		for (int i = 0; i < len; i++)
		{
			if (char.IsWhiteSpace(text[offset + i]))
			{
				flag = false;
			}
			else if (!flag)
			{
				flag = true;
				if (char.IsUpper(text, offset + i))
				{
					num++;
				}
			}
		}
		return num;
	}

	private static int GetEmptyLineCount(string text, int offset, int len)
	{
		int num = 1;
		for (int i = 0; i < len; i++)
		{
			if (text[offset + i] == '\v')
			{
				num++;
			}
			else if (!char.IsWhiteSpace(text[offset + i]))
			{
				return 0;
			}
		}
		return num;
	}

	private static int CalcWordCount(string text, List<int> linepos, List<int> wordcount)
	{
		int num = 0;
		wordcount.Clear();
		for (int i = 1; i < linepos.Count; i++)
		{
			int num2 = WordCount(text, linepos[i - 1], linepos[i] - linepos[i - 1]);
			wordcount.Add(num2);
			num += num2;
		}
		return num;
	}

	internal static void CheckCandidate(List<DateExtractorRuleMatchInfo> infos, int index)
	{
		List<DateExtractorFeature> features = infos[index].Features;
		features.Add(new DateExtractorFeature(4001, index));
		features.Add(new DateExtractorFeature(4002, infos.Count));
		features.Add(new DateExtractorFeature(4008, infos.Count - index - 1));
		if (index == 0)
		{
			features.Add(new DateExtractorFeature(4003, 1));
			features.Add(new DateExtractorFeature(4005, -1));
		}
		else
		{
			features.Add(new DateExtractorFeature(4003, 0));
			int linenumber = infos[index].Tokens[0].linenumber;
			int linenumber2 = infos[index - 1].Tokens[0].linenumber;
			features.Add(new DateExtractorFeature(4005, linenumber - linenumber2));
		}
		if (index + 1 == infos.Count)
		{
			features.Add(new DateExtractorFeature(4004, 1));
			features.Add(new DateExtractorFeature(4006, -1));
		}
		else
		{
			features.Add(new DateExtractorFeature(4004, 0));
			int linenumber3 = infos[index].Tokens[0].linenumber;
			int linenumber4 = infos[index + 1].Tokens[0].linenumber;
			features.Add(new DateExtractorFeature(4006, linenumber4 - linenumber3));
		}
		int num = 0;
		for (int i = 0; i < infos.Count; i++)
		{
			if (i != index && ExtractedDate.Compare(infos[index].result.time, infos[i].result.time) < 0)
			{
				num++;
			}
		}
		features.Add(new DateExtractorFeature(4007, num));
	}

	internal static void CheckSurText(List<DateExtractorRuleMatchInfo> infos, int index, string text, List<int> linepos, List<int> WordCounts, int totalword)
	{
		int linenumber = infos[index].Tokens[0].linenumber;
		List<DateExtractorFeature> features = infos[index].Features;
		if (linenumber > 0)
		{
			features.Add(new DateExtractorFeature(2001, linepos[linenumber] - linepos[linenumber - 1]));
			features.Add(new DateExtractorFeature(2003, WordCounts[linenumber - 1]));
			int num = 0;
			for (int num2 = linenumber - 1; num2 >= 0; num2--)
			{
				int emptyLineCount = GetEmptyLineCount(text, linepos[num2], linepos[num2 + 1] - linepos[num2]);
				if (emptyLineCount == 0)
				{
					break;
				}
				num += emptyLineCount;
			}
			features.Add(new DateExtractorFeature(2012, num));
		}
		else
		{
			features.Add(new DateExtractorFeature(2001, -1));
			features.Add(new DateExtractorFeature(2003, -1));
			features.Add(new DateExtractorFeature(2012, -1));
		}
		if (linenumber + 1 < linepos.Count - 1)
		{
			features.Add(new DateExtractorFeature(2002, linepos[linenumber + 2] - linepos[linenumber + 1]));
			features.Add(new DateExtractorFeature(2004, WordCounts[linenumber + 1]));
		}
		else
		{
			features.Add(new DateExtractorFeature(2002, -1));
			features.Add(new DateExtractorFeature(2004, -1));
		}
		int num3 = 0;
		int num4 = infos[index].Begin() - 1;
		while (num4 >= linepos[infos[index].LineNumber()] && char.IsWhiteSpace(text, num4))
		{
			num3++;
			num4--;
		}
		features.Add(new DateExtractorFeature(2005, num3));
		num3 = 0;
		for (int i = infos[index].Begin() + infos[index].Length(); i < linepos[infos[index].LineNumber() + 1] && char.IsWhiteSpace(text, i); i++)
		{
			num3++;
		}
		features.Add(new DateExtractorFeature(2006, num3));
		num3 = 0;
		int value = -1;
		int value2 = -1;
		int value3 = -1;
		for (int j = linepos[infos[index].LineNumber()]; j < infos[index].Begin(); j++)
		{
			if (char.IsUpper(text, j))
			{
				num3++;
			}
			if (text[j] == ':')
			{
				value = infos[index].Begin() - j;
			}
			if (text[j] == '-')
			{
				value2 = infos[index].Begin() - j;
			}
			if (text[j] == '\t')
			{
				value3 = infos[index].Begin() - j;
			}
		}
		features.Add(new DateExtractorFeature(2007, num3));
		features.Add(new DateExtractorFeature(2009, value));
		features.Add(new DateExtractorFeature(2010, value3));
		features.Add(new DateExtractorFeature(2011, value2));
		features.Add(new DateExtractorFeature(2008, CapitaWordCount(text, linepos[infos[index].LineNumber()], infos[index].Begin() - linepos[infos[index].LineNumber()])));
		features.Add(new DateExtractorFeature(3001, linenumber));
		features.Add(new DateExtractorFeature(3003, WordCounts.Count));
		features.Add(new DateExtractorFeature(3002, WordCounts.Count - linenumber));
		features.Add(new DateExtractorFeature(3103, linepos[infos[index].LineNumber() + 1] - linepos[infos[index].LineNumber()]));
		features.Add(new DateExtractorFeature(3101, infos[index].Begin() - linepos[infos[index].LineNumber()]));
		features.Add(new DateExtractorFeature(3102, linepos[infos[index].LineNumber() + 1] - infos[index].Begin() - infos[index].Length()));
		features.Add(new DateExtractorFeature(3004, infos[index].Length()));
		features.Add(new DateExtractorFeature(3201, infos[index].Begin()));
		features.Add(new DateExtractorFeature(3202, text.Length - infos[index].Begin()));
		features.Add(new DateExtractorFeature(3203, text.Length));
		int num5 = WordCount(text, linepos[infos[index].LineNumber()], infos[index].Begin() - linepos[infos[index].LineNumber()]);
		int num6 = WordCount(text, infos[index].Begin() + infos[index].Length(), linepos[infos[index].LineNumber() + 1] - infos[index].Begin() - infos[index].Length());
		features.Add(new DateExtractorFeature(3301, num5));
		features.Add(new DateExtractorFeature(3302, num6));
		features.Add(new DateExtractorFeature(3303, WordCounts[linenumber]));
		int num7 = 0;
		int num8 = 0;
		for (int k = 1; k < linenumber; k++)
		{
			num7 += WordCounts[k - 1];
		}
		num8 = totalword - num7 - WordCounts[linenumber];
		num7 += num5;
		num8 += num6;
		features.Add(new DateExtractorFeature(3401, num7));
		features.Add(new DateExtractorFeature(3402, num8));
		features.Add(new DateExtractorFeature(3403, totalword));
	}
}
