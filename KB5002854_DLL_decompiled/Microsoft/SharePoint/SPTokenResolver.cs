using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPTokenResolver
{
	internal enum SPTokenEncoding
	{
		None,
		HtmlUrlAttributeEncode,
		UrlKeyValueEncode,
		HtmlEncode,
		EcmaScriptStringLiteralEncode
	}

	internal class TokenComparer : IComparer<int>
	{
		public int Compare(int length1, int length2)
		{
			return length2 - length1;
		}
	}

	public delegate string GetTokenValueCallback();

	public delegate string EncodingCallback(string tokenValue);

	internal const string AppContextTildeToken = "~appContextToken";

	internal const string AppContextCurlyBraceToken = "{AppContextToken}";

	internal const string SiteTildeToken = "~site";

	internal const string SiteCurlyBraceToken = "{Site}";

	internal const string SiteCollectionTildeToken = "~siteCollection";

	internal const string SiteCollectionCurlyBraceToken = "{SiteCollection}";

	internal const string LanguageTildeToken = "~language";

	internal const string LanguageCurlyBraceToken = "{Language}";

	internal const string LayoutsTildeToken = "~layouts";

	internal const string LayoutsCurlyBraceToken = "{Layouts}";

	internal const string ControlTemplatesTildeToken = "~controlTemplates";

	internal const string ControlTemplatesCurlyBraceToken = "{ControlTemplates}";

	internal const int MinTokenNameLength = 5;

	private const int MinEncodingNameLength = 10;

	private static IDictionary<string, SPTokenEncoding> s_encodingMethods = null;

	private static object s_lock = new object();

	internal static string ResolveAndEncode(string input, IDictionary<string, GetTokenValueCallback> tokens)
	{
		return ResolveAndEncode(input, tokens, SPTokenEncoding.None, 0, 0, 0);
	}

	private static string ResolveAndEncode(string input, IDictionary<string, GetTokenValueCallback> tokens, SPTokenEncoding encoding, int nestingDepth, int callDepth, int charsProcessed)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		if (callDepth > 20)
		{
			return input;
		}
		if (charsProcessed == 0 && input.Length >= 5 && '~' == input[0] && 's' == input[1])
		{
			input = SPUtility.GetServerRelativeUrlFromPrefixedUrl(input);
		}
		string before = null;
		string after = null;
		for (int i = 0; i < input.Length; i++)
		{
			if ('(' == input[i])
			{
				SPTokenEncoding sPTokenEncoding = SplitOnEncodingStart(input, i, out before, out after);
				if (sPTokenEncoding != SPTokenEncoding.None)
				{
					if (nestingDepth == 0)
					{
						return ResolveTokens(before, tokens, null, onlyResolveAtStart: false) + Encode(ResolveAndEncode(after, tokens, sPTokenEncoding, nestingDepth + 1, callDepth + 1, charsProcessed + before.Length), encoding);
					}
					return ResolveTokens(before, tokens, null, onlyResolveAtStart: false) + ResolveAndEncode(after, tokens, sPTokenEncoding, nestingDepth + 1, callDepth + 1, charsProcessed + before.Length);
				}
			}
			else if (')' == input[i] && nestingDepth > 0)
			{
				SplitOnEncodingEnd(input, i, out before, out after);
				return Encode(ResolveTokens(before, tokens, null, onlyResolveAtStart: false), encoding) + ResolveAndEncode(after, tokens, SPTokenEncoding.None, nestingDepth - 1, callDepth + 1, charsProcessed + before.Length);
			}
		}
		return Encode(ResolveTokens(input, tokens, null, onlyResolveAtStart: false), encoding);
	}

	private static SPTokenEncoding SplitOnEncodingStart(string input, int openParenIndex, out string before, out string after)
	{
		string text = null;
		string text2 = null;
		SPTokenEncoding value = SPTokenEncoding.None;
		if (openParenIndex >= 10)
		{
			text = input.Substring(openParenIndex - 10, 10);
			if (s_encodingMethods == null)
			{
				lock (s_lock)
				{
					if (s_encodingMethods == null)
					{
						Dictionary<string, SPTokenEncoding> dictionary = new Dictionary<string, SPTokenEncoding>(4, StringComparer.Ordinal);
						dictionary.Add("BUTEENCODE", SPTokenEncoding.HtmlUrlAttributeEncode);
						dictionary.Add("ALUEENCODE", SPTokenEncoding.UrlKeyValueEncode);
						dictionary.Add("HTMLENCODE", SPTokenEncoding.HtmlEncode);
						dictionary.Add("ERALENCODE", SPTokenEncoding.EcmaScriptStringLiteralEncode);
						s_encodingMethods = dictionary;
					}
				}
			}
			if (s_encodingMethods.TryGetValue(text.ToUpperInvariant(), out value))
			{
				text2 = value.ToString();
				text2 = text2.Substring(0, text2.Length - 10).ToUpperInvariant();
			}
			else
			{
				text2 = string.Empty;
				value = SPTokenEncoding.None;
			}
		}
		after = ((openParenIndex + 1 == input.Length) ? string.Empty : input.Substring(openParenIndex + 1));
		if (text2 == null || openParenIndex < 10 + text2.Length)
		{
			before = input.Substring(0, openParenIndex + 1);
		}
		else
		{
			for (int i = 0; i < text2.Length; i++)
			{
				if (char.ToUpper(input[openParenIndex - (10 + text2.Length) + i], CultureInfo.InvariantCulture) != text2[i])
				{
					before = input.Substring(0, openParenIndex + 1);
					return SPTokenEncoding.None;
				}
			}
			if (openParenIndex - (10 + text2.Length) == 0)
			{
				before = string.Empty;
			}
			else
			{
				before = input.Substring(0, openParenIndex - (10 + text2.Length));
			}
		}
		return value;
	}

	private static void SplitOnEncodingEnd(string input, int closeParenIndex, out string before, out string after)
	{
		before = ((closeParenIndex == 0) ? string.Empty : input.Substring(0, closeParenIndex));
		after = ((closeParenIndex + 1 == input.Length) ? string.Empty : input.Substring(closeParenIndex + 1));
	}

	private static string Encode(string input, SPTokenEncoding encoding)
	{
		switch (encoding)
		{
		case SPTokenEncoding.HtmlUrlAttributeEncode:
			input = SPHttpUtility.HtmlUrlAttributeEncode(input);
			break;
		case SPTokenEncoding.UrlKeyValueEncode:
			input = SPHttpUtility.UrlKeyValueEncode(input);
			break;
		case SPTokenEncoding.HtmlEncode:
			input = SPHttpUtility.HtmlEncode(input);
			break;
		case SPTokenEncoding.EcmaScriptStringLiteralEncode:
			input = SPHttpUtility.EcmaScriptStringLiteralEncode(input);
			break;
		default:
			throw new NotImplementedException();
		case SPTokenEncoding.None:
			break;
		}
		return input;
	}

	internal static string ResolveTokens(string input, IDictionary<string, GetTokenValueCallback> tokens, EncodingCallback encodingCallback, bool onlyResolveAtStart)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = (onlyResolveAtStart ? 1 : input.Length);
		for (int i = 0; i < num2; i++)
		{
			bool flag = false;
			int j = -1;
			char c = input[i];
			if (c == '{' || (c == '~' && i == 0))
			{
				for (j = i + 1; j < input.Length; j++)
				{
					if ((input[j] == '}' && c == '{') || (input[j] == '/' && c == '~') || (j + 1 >= input.Length && c == '~'))
					{
						if (c == '~' && input[j] == '/')
						{
							j--;
						}
						flag = true;
						break;
					}
					if (input[j] == '{' || input[j] == '~')
					{
						i = j - 1;
					}
				}
			}
			if (!flag)
			{
				continue;
			}
			stringBuilder.Append(input.Substring(num, i - num));
			string key = input.Substring(i, j - i + 1);
			string text = null;
			if (tokens.TryGetValue(key, out var value))
			{
				text = value();
				if (encodingCallback != null && !string.IsNullOrEmpty(text))
				{
					text = encodingCallback(text);
				}
				stringBuilder.Append(text);
				num = j + 1;
				i = j;
			}
			else
			{
				num = i;
			}
		}
		stringBuilder.Append(input.Substring(num, input.Length - num));
		return stringBuilder.ToString();
	}
}
