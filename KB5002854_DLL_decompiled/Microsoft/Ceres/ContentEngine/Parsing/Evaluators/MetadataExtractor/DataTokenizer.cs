using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DataTokenizer
{
	private static Regex timeregex = new Regex("\\A(\\d)?\\d:\\d\\d(:\\d\\d)?");

	private static Regex numberregex = new Regex("[0-9]+");

	private Dictionary<string, DateTokenItem> tokens;

	private Regex regex;

	private static DateExtractorToken IsTimeToken(string str, int startpos)
	{
		Match match = timeregex.Match(str.Substring(startpos));
		if (match.Success)
		{
			DateExtractorToken dateExtractorToken = new DateExtractorToken();
			dateExtractorToken.flag = DateExtractorTokenFlag.TOKEN_TIME;
			dateExtractorToken.value = 0;
			dateExtractorToken.offset = startpos;
			dateExtractorToken.len = match.Length;
			dateExtractorToken.linenumber = 0;
			return dateExtractorToken;
		}
		return null;
	}

	private static DateExtractorToken IsNumberToken(string str, int startpos)
	{
		Match match = numberregex.Match(str, startpos);
		if (match.Success && match.Index == startpos)
		{
			DateExtractorToken dateExtractorToken = new DateExtractorToken();
			dateExtractorToken.flag = DateExtractorTokenFlag.TOKEN_NONE;
			dateExtractorToken.len = match.Length;
			dateExtractorToken.offset = startpos;
			dateExtractorToken.linenumber = 0;
			dateExtractorToken.value = 0;
			if (dateExtractorToken.len >= 8)
			{
				dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_BIGNUMBER;
			}
			if (dateExtractorToken.len <= 4)
			{
				dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_NUMBER;
				int num = int.Parse(match.Value);
				if (dateExtractorToken.len == 4)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DIGIT4;
					if (num > 1000 && num < 3000)
					{
						dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_YEAR;
					}
				}
				if (dateExtractorToken.len == 2)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DIGIT2;
					if (num > 80 || num < 30)
					{
						dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_YEAR;
					}
				}
				if (dateExtractorToken.len <= 2 && num > 0)
				{
					if (num <= 31)
					{
						dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DAY;
					}
					if (num <= 12)
					{
						dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_MONTH;
					}
				}
				dateExtractorToken.value = num;
			}
			return dateExtractorToken;
		}
		return null;
	}

	private static DateExtractorToken IsCJKNumberToken(string str, int startpos)
	{
		int number = 0;
		bool digit = false;
		bool digit2 = false;
		int num = CJKNumberParser.TryParserCJKNumber(str, startpos, ref number, ref digit, ref digit2);
		if (num > 0)
		{
			DateExtractorToken dateExtractorToken = new DateExtractorToken();
			dateExtractorToken.flag = DateExtractorTokenFlag.TOKEN_NUMBER;
			dateExtractorToken.len = num;
			dateExtractorToken.offset = startpos;
			dateExtractorToken.linenumber = 0;
			dateExtractorToken.value = number;
			if (digit)
			{
				dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DIGIT2;
				if (number > 80 || number < 30)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_YEAR;
				}
			}
			if (digit2)
			{
				dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DIGIT4;
				if (number > 1000 && number < 3000)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_YEAR;
				}
			}
			if (number > 0)
			{
				if (number <= 31)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_DAY;
				}
				if (number <= 12)
				{
					dateExtractorToken.flag |= DateExtractorTokenFlag.TOKEN_MONTH;
				}
			}
			return dateExtractorToken;
		}
		return null;
	}

	internal DataTokenizer(CultureInfo c)
	{
		tokens = new Dictionary<string, DateTokenItem>();
		CultureInfo en = new CultureInfo("en-us");
		List<DateTokenItem> list = new List<DateTokenItem>();
		list.AddRange(DateTokenItem.items);
		list.AddRange(DateTokenItem.GetMonthName(c, en));
		foreach (DateTokenItem item in list)
		{
			if (!tokens.ContainsKey(item.str))
			{
				tokens.Add(item.str, item);
			}
		}
		IEnumerable<string> sl = from i in list
			orderby i.str.Length descending
			select i.str;
		regex = new Regex(RegexTokenHelper.MergeRegex(sl), RegexOptions.IgnoreCase);
	}

	internal DateExtractorToken GetToken(string str, int startpos)
	{
		Match match = regex.Match(str, startpos);
		if (match.Success)
		{
			string key = match.Value.ToLower();
			DateTokenItem dateTokenItem = tokens[key];
			if (dateTokenItem.type == DateExtractorTokenFlag.TOKEN_BIGNUMBER)
			{
				DateExtractorToken dateExtractorToken = IsTimeToken(str, match.Index);
				if (dateExtractorToken != null)
				{
					return dateExtractorToken;
				}
				return IsNumberToken(str, match.Index);
			}
			if (dateTokenItem.type == DateExtractorTokenFlag.TOKEN_CJKNUMBER)
			{
				return IsCJKNumberToken(str, match.Index);
			}
			DateExtractorToken dateExtractorToken2 = new DateExtractorToken();
			dateExtractorToken2.flag = dateTokenItem.type;
			dateExtractorToken2.len = match.Length;
			dateExtractorToken2.offset = match.Index;
			dateExtractorToken2.linenumber = 0;
			dateExtractorToken2.value = dateTokenItem.value;
			return dateExtractorToken2;
		}
		return null;
	}

	internal IEnumerable<DateExtractorToken> GetAllToken(string str)
	{
		int pos = 0;
		while (pos < str.Length)
		{
			DateExtractorToken tmp = GetToken(str, pos);
			if (tmp != null)
			{
				DateExtractorToken v = tmp;
				pos = v.offset + v.len;
				yield return v;
				continue;
			}
			break;
		}
	}

	internal void Tokenize(DateParserTmpResult result, string text)
	{
		result.tokens = new List<DateExtractorToken>(GetAllToken(text));
		int num = 0;
		while (num + 1 < result.tokens.Count)
		{
			if (result.tokens[num].len + result.tokens[num].offset == result.tokens[num + 1].offset)
			{
				_ = result.tokens[num].flag;
				_ = result.tokens[num + 1].flag;
				if ((result.tokens[num].flag & DateExtractorTokenFlag.TOKEN_CJK_YEARPREFIX) > DateExtractorTokenFlag.TOKEN_NONE && (result.tokens[num + 1].flag & DateExtractorTokenFlag.TOKEN_NUMBER) > DateExtractorTokenFlag.TOKEN_NONE)
				{
					result.tokens[num + 1].value += result.tokens[num].value;
					result.tokens[num + 1].offset = result.tokens[num].offset;
					result.tokens[num + 1].len += result.tokens[num].len;
					result.tokens[num + 1].flag = (DateExtractorTokenFlag)32772;
					result.tokens.RemoveAt(num);
					continue;
				}
				if ((result.tokens[num].flag & DateExtractorTokenFlag.TOKEN_YEAR) > DateExtractorTokenFlag.TOKEN_NONE && (result.tokens[num + 1].flag & DateExtractorTokenFlag.TOKEN_CJK_YEAR) > DateExtractorTokenFlag.TOKEN_NONE)
				{
					result.tokens[num].len += result.tokens[num + 1].len;
					result.tokens[num].flag &= (DateExtractorTokenFlag)(-4);
					result.tokens.RemoveAt(num + 1);
					continue;
				}
				if ((result.tokens[num].flag & DateExtractorTokenFlag.TOKEN_MONTH) > DateExtractorTokenFlag.TOKEN_NONE && (result.tokens[num + 1].flag & DateExtractorTokenFlag.TOKEN_CJK_MONTH) > DateExtractorTokenFlag.TOKEN_NONE)
				{
					result.tokens[num].len += result.tokens[num + 1].len;
					result.tokens[num].flag &= (DateExtractorTokenFlag)(-6);
					result.tokens[num].flag |= DateExtractorTokenFlag.TOKEN_MONTHNAME_LONG;
					result.tokens.RemoveAt(num + 1);
					continue;
				}
				if ((result.tokens[num].flag & DateExtractorTokenFlag.TOKEN_DAY) > DateExtractorTokenFlag.TOKEN_NONE && (result.tokens[num + 1].flag & DateExtractorTokenFlag.TOKEN_CJK_DAY) > DateExtractorTokenFlag.TOKEN_NONE)
				{
					result.tokens[num].len += result.tokens[num + 1].len;
					result.tokens[num].flag &= (DateExtractorTokenFlag)(-7);
					result.tokens.RemoveAt(num + 1);
					continue;
				}
			}
			num++;
		}
	}
}
