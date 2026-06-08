using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal abstract class ClauseBase
{
	protected readonly string SqlSentenceStatement;

	internal SQLParser parentSQLParser;

	protected StateUnit root;

	public StateUnit RootUnit
	{
		get
		{
			return root;
		}
		protected set
		{
			root = value;
		}
	}

	private ClauseBase()
	{
	}

	public ClauseBase(string sqlSentence, SQLParser parentParser)
	{
		parentSQLParser = parentParser;
		SqlSentenceStatement = sqlSentence;
		if (string.IsNullOrEmpty(SqlSentenceStatement))
		{
			ULS.SendTraceTag(373380u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisStatementIsEmpty"));
		}
		else
		{
			SqlSentenceStatement = SqlSentenceStatement.Trim();
		}
		CheckSyntax();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (RootUnit == null)
		{
			stringBuilder.AppendLine("RootUnit is null.");
		}
		else
		{
			StateUnit stateUnit = RootUnit;
			int num = 1;
			while (stateUnit != null)
			{
				stringBuilder.AppendLine(num.ToString(CultureInfo.CurrentCulture) + "th StateUnit: ");
				stringBuilder.AppendLine(stateUnit.ToString());
				stringBuilder.AppendLine();
				stateUnit = stateUnit.nextSibbling;
				num = checked(num + 1);
			}
		}
		return stringBuilder.ToString();
	}

	public abstract Exception CreateException(string message);

	protected abstract StateUnit ExtractStateUnit();

	public virtual void CheckSyntax()
	{
		root = ExtractStateUnit();
	}

	internal string NormalizeQuotaAndPredicateAndParenthese(string sentence)
	{
		return TryNormalizeQuotaAndPredicateAndParenthese(sentence, parentSQLParser.normalizeDictionary);
	}

	internal static string TryNormalizeQuotaAndPredicateAndParenthese(string sentence, Dictionary<string, string> normalizeDictionary)
	{
		sentence = TryNormalizeQuotaAndPredicate(sentence, normalizeDictionary);
		while (true)
		{
			string outerMostParenthese = StringHelper.GetOuterMostParenthese(sentence);
			if (string.IsNullOrEmpty(outerMostParenthese))
			{
				break;
			}
			if (outerMostParenthese.Trim(' ', '(', ')') == string.Empty)
			{
				ULS.SendTraceTag(373381u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
				return null;
			}
			string newValue = TryAddToNormalizeDictionaryValue(normalizeDictionary, outerMostParenthese, allowRepeat: false);
			sentence = sentence.Replace(outerMostParenthese, newValue);
		}
		return sentence;
	}

	internal static string GetRandomKey()
	{
		return Guid.NewGuid().ToString();
	}

	internal string NormalizeQuotaAndPredicate(string statement)
	{
		return TryNormalizeQuotaAndPredicate(statement, parentSQLParser.normalizeDictionary);
	}

	internal static string TryNormalizeQuotaAndPredicate(string statement, Dictionary<string, string> normalizeDictionary)
	{
		statement = TryNormalizeQuota(statement, normalizeDictionary);
		statement = statement.ToLowerInvariant().Trim();
		statement = statement.Replace("in_folder (", "in_folder(");
		int num = 0;
		int num2 = 0;
		checked
		{
			while (true)
			{
				num = statement.IndexOf("in_folder(", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					break;
				}
				num2 = statement.IndexOf(')', num);
				if (num2 == -1)
				{
					ULS.SendTraceTag(373382u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisInFolderSyntaxError"));
				}
				string oldValue = statement.Substring(num, num2 - num + 1);
				num += "in_folder(".Length;
				string text = statement.Substring(num, num2 - num);
				string text2 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "in_folder", allowRepeat: false);
				text = text2 + "=" + text;
				statement = statement.Replace(oldValue, text);
			}
			statement = statement.Replace("in_tree (", "in_tree(");
			while (true)
			{
				num = statement.IndexOf("in_tree(", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					break;
				}
				num2 = statement.IndexOf(')', num);
				if (num2 == -1)
				{
					ULS.SendTraceTag(373383u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisInTreeSyntaxError"));
				}
				string oldValue2 = statement.Substring(num, num2 - num + 1);
				num += "in_tree(".Length;
				string text3 = statement.Substring(num, num2 - num);
				string text4 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "in_tree", allowRepeat: false);
				text3 = text4 + "=" + text3;
				statement = statement.Replace(oldValue2, text3);
			}
			statement = statement.Replace(" in (", " in(");
			while (true)
			{
				int num3 = statement.IndexOf("any ", StringComparison.OrdinalIgnoreCase);
				if (num3 == -1)
				{
					break;
				}
				int num4 = num3 + "any ".Length;
				num2 = statement.IndexOf(' ', num4);
				int num5 = statement.IndexOf(')', num2);
				if (num2 == -1 || num2 + 4 > statement.Length || statement.Substring(num2 + 1, 3) != "in(" || num5 == -1)
				{
					ULS.SendTraceTag(373384u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisInAnySyntaxError"));
				}
				string value = statement.Substring(num4, num5 - num4 + 1).Trim();
				string text5 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "any", allowRepeat: true);
				string text6 = TryAddToNormalizeDictionaryValue(normalizeDictionary, value, allowRepeat: false);
				string newValue = text5 + "=" + text6;
				string oldValue3 = statement.Substring(num3, num5 - num3 + 1).Trim();
				statement = statement.Replace(oldValue3, newValue);
			}
			statement = statement.Replace(" in (", " in(");
			while (true)
			{
				int num6 = statement.IndexOf(" in(", StringComparison.OrdinalIgnoreCase);
				if (num6 == -1)
				{
					break;
				}
				StringHelper.ExtractPreviousWord(statement, num6, out var indexLeftMostPos);
				int num7 = statement.IndexOf(')', num6);
				if (num7 == -1)
				{
					ULS.SendTraceTag(373385u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisInAnySyntaxError"));
				}
				string text7 = statement.Substring(indexLeftMostPos, num7 - indexLeftMostPos + 1);
				string text8 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "in", allowRepeat: true);
				string text9 = TryAddToNormalizeDictionaryValue(normalizeDictionary, text7, allowRepeat: false);
				string newValue2 = text8 + "=" + text9;
				statement = statement.Replace(text7, newValue2);
			}
			statement = statement.Replace("contains (", "contains(");
			int num8 = 0;
			while (true)
			{
				int num9 = statement.IndexOf("contains(", StringComparison.OrdinalIgnoreCase);
				if (num9 == -1)
				{
					break;
				}
				int num10 = statement.IndexOf(')', num9);
				if (num10 == -1 || num8 > 1)
				{
					ULS.SendTraceTag(373386u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisContainsSyntaxError"));
				}
				int num11 = num9 + "contains(".Length;
				string text10 = statement.Substring(num11, num10 - num11);
				string text11 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "contains", allowRepeat: true);
				if (text10.Contains(','))
				{
					string text12 = TryAddToNormalizeDictionaryValue(normalizeDictionary, text10, allowRepeat: false);
					text10 = text12;
				}
				string newValue3 = text11 + "=" + text10;
				string oldValue4 = statement.Substring(num9, num10 - num9 + 1);
				statement = statement.Replace(oldValue4, newValue3);
				num8++;
			}
			statement = statement.Replace("score (", "score(");
			num = 0;
			while (true)
			{
				num = statement.IndexOf("score(", StringComparison.OrdinalIgnoreCase);
				if (num == -1)
				{
					break;
				}
				num2 = statement.IndexOf(')', num);
				if (num2 == -1)
				{
					ULS.SendTraceTag(373387u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisScoreSyntaxError"));
				}
				int num12 = num + "score(".Length;
				string text13 = statement.Substring(num12, num2 - num12);
				if (!string.IsNullOrEmpty(text13.Trim()))
				{
					ULS.SendTraceTag(373388u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "ClauseBase::TryNormalizeQuotaAndPredicate - Syntax error: missing closing ')'. statement='{0}'. Throwing.", (statement != null) ? statement : "NULL");
					throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisScoreSyntaxError"));
				}
				string oldValue5 = statement.Substring(num, num2 - num + 1);
				string newValue4 = TryAddToNormalizeDictionaryValue(normalizeDictionary, "score", allowRepeat: false);
				statement = statement.Replace(oldValue5, newValue4);
			}
			return statement;
		}
	}

	internal string NormalizeQuota(string statement)
	{
		while (statement.Contains("  "))
		{
			statement = statement.Replace("  ", " ");
		}
		while (true)
		{
			string text = StringHelper.ExtractQuotedString(statement, 0);
			if (text == null)
			{
				break;
			}
			string randomKey = GetRandomKey();
			statement = statement.Replace(text, randomKey);
			parentSQLParser.normalizeDictionary.Add(randomKey, text);
		}
		return statement;
	}

	private static string TryNormalizeQuota(string statement, Dictionary<string, string> dictionary)
	{
		statement = statement.Replace("(", " ( ");
		statement = statement.Replace(")", " ) ");
		while (statement.Contains("  "))
		{
			statement = statement.Replace("  ", " ");
		}
		foreach (string key in dictionary.Keys)
		{
			if (dictionary[key].StartsWith("\"", StringComparison.OrdinalIgnoreCase) && dictionary[key].EndsWith("\"", StringComparison.OrdinalIgnoreCase))
			{
				statement = statement.Replace(dictionary[key], key);
			}
		}
		while (true)
		{
			string text = StringHelper.ExtractQuotedString(statement, 0);
			if (text == null)
			{
				break;
			}
			string newValue = TryAddToNormalizeDictionaryValue(dictionary, text, allowRepeat: false);
			statement = statement.Replace(text, newValue);
		}
		return statement;
	}

	private static string TryAddToNormalizeDictionaryValue(Dictionary<string, string> dictionary, string value, bool allowRepeat)
	{
		string text = GetDictionaryKey(dictionary, value);
		if (allowRepeat || string.IsNullOrEmpty(text))
		{
			text = GetRandomKey();
			dictionary.Add(text, value);
		}
		return text;
	}

	private static string GetDictionaryKey(Dictionary<string, string> dictionary, string value)
	{
		foreach (string key in dictionary.Keys)
		{
			if (string.Equals(dictionary[key], value, StringComparison.OrdinalIgnoreCase))
			{
				return key;
			}
		}
		return null;
	}

	internal static string TryDeNormalize(string sentence, Dictionary<string, string> dictionary)
	{
		sentence = TryNormalizeQuota(sentence, dictionary);
		sentence = sentence.ToLowerInvariant();
		checked
		{
			foreach (string key in dictionary.Keys)
			{
				if (!SQLParser.IsPredicateKeyword(dictionary[key]))
				{
					continue;
				}
				if (string.Equals(dictionary[key], "score", StringComparison.OrdinalIgnoreCase))
				{
					sentence = sentence.Replace(key, "score()");
					continue;
				}
				if (string.Equals(dictionary[key], "any", StringComparison.OrdinalIgnoreCase))
				{
					if (sentence.Equals(key, StringComparison.OrdinalIgnoreCase))
					{
						return "any";
					}
					if (sentence.Contains(key.ToLowerInvariant()))
					{
						int indexOfEqualSign = sentence.IndexOf('=', sentence.IndexOf(key.ToLowerInvariant()));
						StringHelper.ExtractEquation(sentence, indexOfEqualSign, out var _, out var rightValue, out var wholeEquation);
						string newValue = " any " + dictionary[rightValue];
						sentence = sentence.Replace(wholeEquation, newValue);
					}
					continue;
				}
				if (string.Equals(dictionary[key], "in", StringComparison.OrdinalIgnoreCase))
				{
					if (sentence.Equals(key, StringComparison.OrdinalIgnoreCase))
					{
						return "in";
					}
					if (sentence.Contains(key.ToLowerInvariant()))
					{
						int indexOfEqualSign2 = sentence.IndexOf('=', sentence.IndexOf(key.ToLowerInvariant()));
						StringHelper.ExtractEquation(sentence, indexOfEqualSign2, out var _, out var rightValue2, out var wholeEquation2);
						string newValue2 = dictionary[rightValue2];
						sentence = sentence.Replace(wholeEquation2, newValue2);
					}
					continue;
				}
				int num = sentence.IndexOf(key);
				int num2 = 0;
				if (num != -1)
				{
					num = sentence.IndexOf('=', num);
				}
				if (num != -1)
				{
					num++;
					num2 = sentence.Length - 1;
					int num3 = sentence.IndexOf(" and ", num, StringComparison.OrdinalIgnoreCase);
					if (num3 != -1 && num3 < num2)
					{
						num2 = num3;
					}
					num3 = sentence.IndexOf(" or ", num, StringComparison.OrdinalIgnoreCase);
					if (num3 != -1 && num3 < num2)
					{
						num2 = num3;
					}
					if (num2 == sentence.Length - 1)
					{
						num2++;
					}
					string text = sentence.Substring(num, num2 - num).Trim();
					num = sentence.IndexOf(key);
					string oldValue = sentence.Substring(num, num2 - num).Trim();
					string newValue3 = dictionary[key] + "(" + text + ")";
					sentence = sentence.Replace(oldValue, newValue3);
				}
			}
			string text2 = sentence;
			while (true)
			{
				foreach (string key2 in dictionary.Keys)
				{
					string text3 = sentence.Replace(key2.ToLowerInvariant(), dictionary[key2]);
					if (text3 != sentence)
					{
						text2 = text3;
					}
				}
				if (text2 == sentence)
				{
					break;
				}
				sentence = text2;
			}
			return sentence;
		}
	}

	internal string DeNormalize(string sentence)
	{
		return TryDeNormalize(sentence, parentSQLParser.normalizeDictionary);
	}
}
