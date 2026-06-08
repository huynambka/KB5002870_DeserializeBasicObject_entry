using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class FullTextQueryLexer
{
	private static readonly string s_strParseReg = "(?<operator>\\b((AND)|(OR)|(NOT)|(NEAR))\\b)|(?<punct>\\(|\\))|(?<aggregate>(?<op>((ALL)|(ANY)|(NONE)))\\s*\\((?<tlist>[^\\)]*)\\))|(?<words>(WORDS))|(?<phrase>((?<excluded>-)|(?<included>\\+))?(\"(?<qvalue>((\"\")|[^\"])+)\"\\s*(,)?))|(?<prefix>((?<excluded>-)|(?<included>\\+))?(?<pvalue>[^\\s\"\\(\\),]+)\\*)|(?<term>((?<excluded>-)|(?<included>\\+))?(?<value>([^\\s\"\\(\\),]+)))";

	private static readonly Regex s_parseReg = new Regex(s_strParseReg, RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	private string m_keywords;

	private int m_keywordsMaxNestedParenthesis;

	private List<FullTextParseToken> m_tokens;

	private int m_currentTokenIndex;

	internal int TokenCount => m_tokens.Count;

	internal FullTextParseToken CurrentToken
	{
		get
		{
			if (m_currentTokenIndex >= TokenCount)
			{
				return null;
			}
			return m_tokens[m_currentTokenIndex];
		}
	}

	internal FullTextQueryLexer(string keywords, int keywordsMaxNestedParenthesis)
	{
		m_keywords = keywords;
		m_keywordsMaxNestedParenthesis = keywordsMaxNestedParenthesis;
		MatchCollection matches = s_parseReg.Matches(keywords);
		m_tokens = LoadTokens(matches);
		ResetCurrentToken();
	}

	private void CheckBracketParity(List<FullTextParseToken> tokens)
	{
		int num = 0;
		for (int i = 0; i < tokens.Count; i++)
		{
			FullTextParseToken fullTextParseToken = tokens[i];
			switch (fullTextParseToken.TokenType)
			{
			case FullTextParseTokenType.LBracket:
				num++;
				if (num > m_keywordsMaxNestedParenthesis)
				{
					throw new InvalidOperationException("Too many nested Parenthesis");
				}
				break;
			case FullTextParseTokenType.RBracket:
				num--;
				if (num < 0)
				{
					throw new InvalidOperationException("Non-balansed Parenthesis");
				}
				break;
			}
		}
	}

	private void CheckInclusionsExclusions(List<FullTextParseToken> tokens)
	{
		for (int i = 0; i < tokens.Count; i++)
		{
			if (tokens[i].Included)
			{
				switch (tokens[i].TokenType)
				{
				case FullTextParseTokenType.Word:
				case FullTextParseTokenType.Prefix:
					if (!char.IsLetter(tokens[i].RawString[0]))
					{
						tokens[i].RawString = "+" + tokens[i].RawString;
						tokens[i].Included = false;
						tokens[i].TokenType = FullTextParseTokenType.Word;
					}
					break;
				}
			}
			else
			{
				if (!tokens[i].Excluded)
				{
					continue;
				}
				switch (tokens[i].TokenType)
				{
				case FullTextParseTokenType.Word:
				case FullTextParseTokenType.Prefix:
					if (!char.IsLetter(tokens[i].RawString[0]))
					{
						tokens[i].RawString = "-" + tokens[i].RawString;
						tokens[i].Excluded = false;
						tokens[i].TokenType = FullTextParseTokenType.Word;
					}
					else
					{
						FullTextParseToken item2 = new FullTextParseToken("-", FullTextParseTokenType.NOT);
						tokens.Insert(i, item2);
						i++;
					}
					break;
				case FullTextParseTokenType.Phrase:
				{
					FullTextParseToken item = new FullTextParseToken("-", FullTextParseTokenType.NOT);
					tokens.Insert(i, item);
					i++;
					break;
				}
				}
			}
		}
	}

	private List<FullTextParseToken> LoadTokens(MatchCollection matches)
	{
		List<FullTextParseToken> list = new List<FullTextParseToken>(matches.Count + 1);
		foreach (Match match in matches)
		{
			string value = match.Groups["operator"].Value;
			string value2 = match.Groups["punct"].Value;
			string value3 = match.Groups["aggregate"].Value;
			string value4 = match.Groups["words"].Value;
			string value5 = match.Groups["phrase"].Value;
			string value6 = match.Groups["prefix"].Value;
			string value7 = match.Groups["term"].Value;
			FullTextParseToken fullTextParseToken = null;
			if (!string.IsNullOrEmpty(value))
			{
				switch (value)
				{
				case "AND":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.AND);
					break;
				case "OR":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.OR);
					break;
				case "NOT":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.NOT);
					break;
				case "NEAR":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.NEAR);
					break;
				}
			}
			else if (!string.IsNullOrEmpty(value2))
			{
				switch (value2)
				{
				case "(":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.LBracket);
					break;
				case ")":
					fullTextParseToken = new FullTextParseToken(match.Value, FullTextParseTokenType.RBracket);
					break;
				}
			}
			else if (!string.IsNullOrEmpty(value3))
			{
				string input = match.Groups["tlist"].Value.Trim();
				input = Regex.Replace(input, "\\s*,\\s*", ",");
				input = Regex.Replace(input, "\\s+", " ");
				switch (match.Groups["op"].Value)
				{
				case "ALL":
					fullTextParseToken = new FullTextParseToken(input, FullTextParseTokenType.ALL);
					break;
				case "ANY":
					fullTextParseToken = new FullTextParseToken(input, FullTextParseTokenType.ANY);
					break;
				case "NONE":
					fullTextParseToken = new FullTextParseToken(input, FullTextParseTokenType.NONE);
					break;
				}
			}
			else if (!string.IsNullOrEmpty(value4))
			{
				fullTextParseToken = new FullTextParseToken(value4, FullTextParseTokenType.WORDS);
			}
			else if (!string.IsNullOrEmpty(value5))
			{
				string rawString = match.Groups["qvalue"].Value.Replace("\"\"", "\"");
				fullTextParseToken = new FullTextParseToken(rawString, FullTextParseTokenType.Phrase, !string.IsNullOrEmpty(match.Groups["excluded"].Value), !string.IsNullOrEmpty(match.Groups["included"].Value));
			}
			else if (!string.IsNullOrEmpty(value6))
			{
				string value8 = match.Groups["pvalue"].Value;
				fullTextParseToken = new FullTextParseToken(value8, FullTextParseTokenType.Prefix, !string.IsNullOrEmpty(match.Groups["excluded"].Value), !string.IsNullOrEmpty(match.Groups["included"].Value));
			}
			else if (!string.IsNullOrEmpty(value7))
			{
				string value9 = match.Groups["value"].Value;
				fullTextParseToken = new FullTextParseToken(value9, FullTextParseTokenType.Word, !string.IsNullOrEmpty(match.Groups["excluded"].Value), !string.IsNullOrEmpty(match.Groups["included"].Value));
			}
			if (fullTextParseToken != null)
			{
				list.Add(fullTextParseToken);
			}
		}
		CheckBracketParity(list);
		CheckInclusionsExclusions(list);
		list.Add(new FullTextParseToken("<EOT>", FullTextParseTokenType.EOT));
		return list;
	}

	internal void NextToken()
	{
		m_currentTokenIndex++;
	}

	internal void ResetCurrentToken()
	{
		m_currentTokenIndex = 0;
	}
}
