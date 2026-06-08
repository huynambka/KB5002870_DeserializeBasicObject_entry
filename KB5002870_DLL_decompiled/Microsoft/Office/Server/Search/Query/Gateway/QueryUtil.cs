using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class QueryUtil
{
	private static readonly string KEYWORD_AND = "and";

	private static Regex scopeRegex = new Regex("[(]?[s|S]cope:([^\\s\")]+|\"(?:[^\"])+\")[)]?", RegexOptions.Compiled);

	private static Regex spaceDelimitedWordChar = new Regex("[\\w-[\\u0E00-\\u0E7F\\u3000-\\uFAFF\\uFF00-\\uFF9F]]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex cjktChar = new Regex("[\\u0E00-\\u0E7F\\u3000-\\uFAFF\\uFF00-\\uFF9F]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static string BuildFQLAndQuery(List<string> queryElements)
	{
		return BuildGenericFQLQuery(KEYWORD_AND, queryElements);
	}

	internal static string BuildGenericFQLQuery(string command, List<string> parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		if (parameters != null && parameters.Count > 0 && !string.IsNullOrEmpty(command))
		{
			stringBuilder.Append(command + "(");
			foreach (string parameter in parameters)
			{
				if (parameter != null && parameter.Length > 0)
				{
					if (num > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(parameter);
					num++;
				}
			}
			stringBuilder.Append(")");
		}
		if (num > 0)
		{
			return stringBuilder.ToString();
		}
		return "";
	}

	internal static string ExtractScopeExpressions(string originalQuery, out List<string> scopes)
	{
		string text = originalQuery;
		scopes = new List<string>();
		if (!string.IsNullOrEmpty(originalQuery))
		{
			MatchCollection matchCollection = scopeRegex.Matches(originalQuery);
			int num = 0;
			foreach (Match item in matchCollection)
			{
				for (int i = 0; i < item.Groups.Count; i++)
				{
					switch (i)
					{
					case 0:
					{
						string value2 = item.Groups[i].Value;
						int num2 = text.IndexOf(value2);
						if (num2 >= 0)
						{
							string value3 = text.Substring(num2, value2.Length);
							text = (text.StartsWith(value3) ? text.Remove(num2, value2.Length) : text.Remove(num2 - 1, value2.Length + 1));
						}
						break;
					}
					case 1:
					{
						string value = item.Groups[i].Value;
						value = value.Replace("\"", string.Empty);
						scopes.Add(value.ToLower(CultureInfo.InvariantCulture));
						break;
					}
					}
				}
				num++;
			}
		}
		return text.Trim();
	}

	internal static string CombineQueryTextAndHiddenConstraints(string queryText, string hiddenConstraints)
	{
		string text = queryText;
		if (queryText == null)
		{
			text = "";
		}
		if (!string.IsNullOrEmpty(hiddenConstraints))
		{
			string text2 = hiddenConstraints.Trim();
			if (!text.Equals("") && !text2.Equals(""))
			{
				text = text + " " + text2;
			}
			else if (text.Equals("") && !text2.Equals(""))
			{
				text = text2;
			}
		}
		return text;
	}

	internal static string SubstituteQueryTerms(string origQuery, Dictionary<string, string> spellCorrections)
	{
		if (string.IsNullOrEmpty(origQuery) || spellCorrections == null)
		{
			return null;
		}
		string text = origQuery;
		foreach (string key in spellCorrections.Keys)
		{
			int num = text.IndexOf(key, StringComparison.InvariantCultureIgnoreCase);
			while (num != -1)
			{
				int num2 = ((num > 0) ? (num - 1) : (-1));
				int num3 = ((num + key.Length < text.Length) ? (num + key.Length) : text.Length);
				if (num2 >= 0)
				{
					Match match = spaceDelimitedWordChar.Match(text.Substring(num2, 1));
					if (match.Success)
					{
						Match match2 = cjktChar.Match(key.Substring(0, 1));
						if (!match2.Success)
						{
							num = text.IndexOf(key, num + key.Length);
							continue;
						}
					}
				}
				if (num3 < text.Length)
				{
					Match match3 = spaceDelimitedWordChar.Match(text.Substring(num3, 1));
					if (match3.Success)
					{
						Match match4 = cjktChar.Match(key.Substring(key.Length - 1, 1));
						if (!match4.Success)
						{
							num = text.IndexOf(key, num + key.Length);
							continue;
						}
					}
				}
				text = text.Substring(0, num) + spellCorrections[key] + text.Substring(num + key.Length);
				num = text.IndexOf(key, num + spellCorrections[key].Length, StringComparison.InvariantCultureIgnoreCase);
			}
		}
		if (!origQuery.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase))
		{
			return text.Trim();
		}
		return null;
	}

	internal static Type GetSystemTypeFromManagedType(ManagedType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		return (type - 1) switch
		{
			2 => typeof(bool), 
			5 => typeof(DateTime), 
			4 => typeof(decimal), 
			3 => typeof(float), 
			1 => typeof(int), 
			0 => typeof(string), 
			_ => typeof(string), 
		};
	}

	internal static string GetValidatedFullTextIndex(List<string> list)
	{
		if (list == null || list.Count == 0)
		{
			return null;
		}
		string text = list[0];
		foreach (string item in list)
		{
			if (!item.Equals(text))
			{
				throw new QueryMalformedException("List does not contain equal elements; first is '" + text + "', mismatch is '" + item + "'");
			}
		}
		return text;
	}
}
