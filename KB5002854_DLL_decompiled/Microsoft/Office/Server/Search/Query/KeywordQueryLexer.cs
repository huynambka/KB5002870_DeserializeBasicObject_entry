using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class KeywordQueryLexer
{
	private static readonly string s_strParseReg = "(?<rw>\\b((AND)|(OR)|(NOT))\\b)|(?<punct>\\(|\\))|(((WORDS)|(ALL)|(ANY)|(NONE))\\([^\\)]*\\))|(?<ci>((?<excluded>-)|\\+)?((?<property>\\w+)|\"(?<property>[^\"]+)\")(?<op>(<>)|(>=)|(<=)|:|=|>|<)(\"(?<qvalue>((\"\")|[^\"])+)\"|(?<value>[^\\s\\(\\)]+)))|(?<ci>\"((\"\")|[^\"])*\")|(?<ci>[^\\s\"\\(\\)]+)";

	private static readonly Regex s_parseReg = new Regex(s_strParseReg, RegexOptions.ExplicitCapture | RegexOptions.Compiled);

	private static readonly Regex s_logicalReg = new Regex("(\\b((AND)|(OR)|(NOT))\\b)|(\\(|\\))", RegexOptions.Compiled);

	private string m_keywords;

	private Guid m_searchServiceApplicationId;

	private string m_searchTerms;

	private int m_iCurrentTokenForProperties;

	private ParseToken m_currentTokenForProperties;

	private List<ParseToken> m_tokens;

	private int m_matchOccurrence;

	internal static string ParseRegexString => s_strParseReg;

	internal int TokenCount => m_tokens.Count - 1;

	internal string SearchTerms => m_searchTerms;

	internal ParseToken CurrentToken => m_currentTokenForProperties;

	internal KeywordQueryLexer(string keywords, ISchemaService schemaInfoGetter, Guid searchApplicationId)
	{
		Initialize(keywords, schemaInfoGetter, searchApplicationId);
	}

	private void Initialize(string keywords, ISchemaService schemaInfoGetter, Guid searchApplicationId)
	{
		m_keywords = keywords;
		if (searchApplicationId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("searchApplicationId");
		}
		m_searchServiceApplicationId = searchApplicationId;
		MatchCollection matches = s_parseReg.Matches(keywords);
		m_tokens = LoadTokens(matches, schemaInfoGetter, searchApplicationId);
		CategorizeTokens(m_tokens);
		m_matchOccurrence = 0;
		string text = s_parseReg.Replace(m_keywords, ReplaceCC);
		if (string.IsNullOrEmpty(s_logicalReg.Replace(text, "").Trim()))
		{
			m_searchTerms = string.Empty;
		}
		else
		{
			m_searchTerms = text;
		}
		m_iCurrentTokenForProperties = -1;
		NextToken();
	}

	internal void NextToken()
	{
		while (m_iCurrentTokenForProperties + 1 < m_tokens.Count)
		{
			m_iCurrentTokenForProperties++;
			m_currentTokenForProperties = m_tokens[m_iCurrentTokenForProperties];
			if (m_currentTokenForProperties.TokenCategory == ParseTokenCategory.ForProperties)
			{
				break;
			}
		}
	}

	private static ParseOperation ConvertToOp(string strOp)
	{
		ParseOperation result = ParseOperation.Colon;
		switch (strOp)
		{
		case ":":
			result = ParseOperation.Colon;
			break;
		case "=":
			result = ParseOperation.Equals;
			break;
		case "<>":
			result = ParseOperation.NotEquals;
			break;
		case ">":
			result = ParseOperation.GreaterThan;
			break;
		case ">=":
			result = ParseOperation.GreaterThanEquals;
			break;
		case "<":
			result = ParseOperation.LessThan;
			break;
		case "<=":
			result = ParseOperation.LessThanEquals;
			break;
		}
		return result;
	}

	private static List<ParseToken> LoadTokens(MatchCollection matches, ISchemaService schemaInfoGetter, Guid searchApplicationId)
	{
		List<ParseToken> list = new List<ParseToken>(matches.Count + 1);
		foreach (Match match in matches)
		{
			string value = match.Groups["property"].Value;
			string value2 = match.Groups["rw"].Value;
			string value3 = match.Groups["punct"].Value;
			ParseToken parseToken = null;
			if (!string.IsNullOrEmpty(value))
			{
				PropertyInformation propertyInformation = schemaInfoGetter.GetPropertyInformation(value, searchApplicationId);
				if (propertyInformation == null)
				{
					parseToken = new ParseTokenFreetext(match.Value);
				}
				else
				{
					string value4 = match.Groups["excluded"].Value;
					string value5 = match.Groups["op"].Value;
					string value6 = match.Groups["value"].Value;
					string value7 = match.Groups["qvalue"].Value;
					bool excluded = !string.IsNullOrEmpty(value4);
					ParseOperation op = ConvertToOp(value5);
					string text = null;
					ParseValueType type;
					if (!string.IsNullOrEmpty(value6))
					{
						type = ParseValueType.Value;
						string text2 = "\"";
						text = value6.Trim(text2.ToCharArray());
					}
					else
					{
						type = ParseValueType.QuotedValue;
						text = value7.Replace("\"\"", "\"");
					}
					parseToken = (string.IsNullOrEmpty(text) ? ((ParseToken)new ParseTokenFreetext(match.Value)) : ((ParseToken)new ParseTokenProperty(match.Value, excluded, value, propertyInformation, op, new ParseValue(type, text))));
				}
			}
			else
			{
				parseToken = (string.IsNullOrEmpty(value2) ? (string.IsNullOrEmpty(value3) ? new ParseTokenFreetext(match.Value) : (value3 switch
				{
					"(" => new ParseToken(match.Value, ParseTokenType.LBracket), 
					")" => new ParseToken(match.Value, ParseTokenType.RBracket), 
					_ => new ParseTokenFreetext(match.Value), 
				})) : (value2 switch
				{
					"AND" => new ParseToken(match.Value, ParseTokenType.AND), 
					"OR" => new ParseToken(match.Value, ParseTokenType.OR), 
					"NOT" => new ParseToken(match.Value, ParseTokenType.NOT), 
					_ => new ParseTokenFreetext(match.Value), 
				}));
			}
			list.Add(parseToken);
		}
		list.Add(new ParseToken("<EOT>", ParseTokenType.EOT));
		return list;
	}

	private static void CategorizeTokens(List<ParseToken> tokens)
	{
		int num = tokens.Count - 1;
		int num2 = 0;
		ParseTokenCategory parseTokenCategory = ParseTokenCategory.Undefined;
		for (int num3 = num - 1; num3 >= 0; num3--)
		{
			ParseToken parseToken = tokens[num3];
			if (parseTokenCategory == ParseTokenCategory.Undefined)
			{
				parseTokenCategory = parseToken.TokenCategory;
			}
			else if (num2 > 0)
			{
				if (parseToken.TokenCategory == ParseTokenCategory.Undefined)
				{
					parseToken.TokenCategory = parseTokenCategory;
				}
				else if (parseToken.TokenCategory != parseTokenCategory)
				{
					throw new QueryMalformedException();
				}
			}
			else
			{
				switch (parseToken.TokenType)
				{
				case ParseTokenType.RBracket:
				case ParseTokenType.Property:
				case ParseTokenType.Freetext:
					parseTokenCategory = parseToken.TokenCategory;
					break;
				default:
					parseToken.TokenCategory = parseTokenCategory;
					break;
				}
			}
			if (parseToken.TokenType == ParseTokenType.RBracket)
			{
				num2++;
			}
			else if (parseToken.TokenType == ParseTokenType.LBracket)
			{
				num2--;
			}
			if (num2 < 0)
			{
				throw new QueryMalformedException();
			}
			if (num2 > 10)
			{
				throw new QueryMalformedException();
			}
		}
		num2 = 0;
		parseTokenCategory = ParseTokenCategory.Undefined;
		for (int i = 0; i < num; i++)
		{
			ParseToken parseToken2 = tokens[i];
			if (parseTokenCategory == ParseTokenCategory.Undefined)
			{
				parseTokenCategory = parseToken2.TokenCategory;
			}
			else if (num2 > 0)
			{
				if (parseToken2.TokenCategory == ParseTokenCategory.Undefined)
				{
					parseToken2.TokenCategory = parseTokenCategory;
				}
				else if (parseToken2.TokenCategory != parseTokenCategory)
				{
					throw new QueryMalformedException();
				}
			}
			else
			{
				switch (parseToken2.TokenType)
				{
				case ParseTokenType.LBracket:
				case ParseTokenType.NOT:
				case ParseTokenType.Property:
				case ParseTokenType.Freetext:
					parseTokenCategory = parseToken2.TokenCategory;
					break;
				case ParseTokenType.OR:
					if (parseTokenCategory != parseToken2.TokenCategory)
					{
						throw new QueryMalformedException();
					}
					break;
				case ParseTokenType.AND:
					if (parseTokenCategory != parseToken2.TokenCategory)
					{
						parseTokenCategory = parseToken2.TokenCategory;
						parseToken2.TokenCategory = ParseTokenCategory.Ignored;
					}
					break;
				default:
					parseToken2.TokenCategory = parseTokenCategory;
					break;
				}
			}
			if (parseToken2.TokenType == ParseTokenType.LBracket)
			{
				num2++;
			}
			else if (parseToken2.TokenType == ParseTokenType.RBracket)
			{
				num2--;
			}
			if (num2 < 0)
			{
				throw new QueryMalformedException();
			}
			if (num2 > 10)
			{
				throw new QueryMalformedException();
			}
		}
	}

	private string ReplaceCC(Match match)
	{
		ParseToken parseToken = m_tokens[m_matchOccurrence];
		m_matchOccurrence++;
		if (parseToken.TokenCategory == ParseTokenCategory.ForFreetext)
		{
			return match.Value;
		}
		return " ";
	}

	private string BuildPropertyConstrainsString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ParseToken token in m_tokens)
		{
			if (token.TokenCategory == ParseTokenCategory.ForProperties)
			{
				stringBuilder.Append(token.RawString);
				stringBuilder.Append(" ");
			}
		}
		return stringBuilder.ToString();
	}
}
