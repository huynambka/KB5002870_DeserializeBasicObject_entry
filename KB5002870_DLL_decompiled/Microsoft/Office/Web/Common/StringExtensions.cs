using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common;

public static class StringExtensions
{
	public static List<string> Split(this string source, char delimiter, char escapeToken, StringSplitOptions options)
	{
		return source.Split(delimiter, escapeToken, options, unescape: false);
	}

	public static List<string> Split(this string source, char delimiter, char escapeToken, StringSplitOptions options, bool unescape)
	{
		List<string> list = new List<string>();
		int num = 0;
		bool flag = false;
		checked
		{
			int i;
			for (i = 0; i < source.Length; i++)
			{
				char c = source[i];
				if (c == escapeToken)
				{
					flag = true;
					continue;
				}
				if (c == delimiter && !flag)
				{
					if (i != num || options != StringSplitOptions.RemoveEmptyEntries)
					{
						string text = source.Substring(num, i - num);
						if (unescape)
						{
							text = text.Unescape(escapeToken);
						}
						list.Add(text);
					}
					num = i + 1;
				}
				flag = false;
			}
			if (i != num || options != StringSplitOptions.RemoveEmptyEntries)
			{
				string text2 = source.Substring(num, i - num);
				if (unescape)
				{
					text2 = text2.Unescape(escapeToken);
				}
				list.Add(text2);
			}
			return list;
		}
	}

	public static string Unescape(this string source, char escapeToken)
	{
		if (string.IsNullOrEmpty(source))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		checked
		{
			for (int i = 0; i < source.Length; i++)
			{
				if (source[i] == escapeToken && i > num)
				{
					stringBuilder.Append(source.Substring(num, i - num));
					num = ++i;
				}
			}
			if (num < source.Length)
			{
				stringBuilder.Append(source.Substring(num, source.Length - num));
			}
			return stringBuilder.ToString();
		}
	}

	public static string GetFirstXChars(this string s, int numChars)
	{
		if (s == null)
		{
			return null;
		}
		if (s.Length >= numChars)
		{
			return s.Substring(0, numChars);
		}
		return s;
	}
}
