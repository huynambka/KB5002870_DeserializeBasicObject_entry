using System;
using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

internal static class QueryOptionUtils
{
	internal static Dictionary<string, string> GetParameterAliases(this List<CustomQueryOptionToken> queryOptions)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		List<CustomQueryOptionToken> list = new List<CustomQueryOptionToken>();
		foreach (CustomQueryOptionToken queryOption in queryOptions)
		{
			if (!string.IsNullOrEmpty(queryOption.Name) && queryOption.Name[0] == '@')
			{
				dictionary[queryOption.Name] = queryOption.Value;
				list.Add(queryOption);
			}
		}
		foreach (CustomQueryOptionToken item in list)
		{
			queryOptions.Remove(item);
		}
		return dictionary;
	}

	internal static string GetQueryOptionValue(this List<CustomQueryOptionToken> queryOptions, string queryOptionName)
	{
		CustomQueryOptionToken customQueryOptionToken = null;
		foreach (CustomQueryOptionToken queryOption in queryOptions)
		{
			if (queryOption.Name == queryOptionName)
			{
				if (customQueryOptionToken != null)
				{
					throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(queryOptionName));
				}
				customQueryOptionToken = queryOption;
			}
		}
		return customQueryOptionToken?.Value;
	}

	internal static string GetQueryOptionValueAndRemove(this List<CustomQueryOptionToken> queryOptions, string queryOptionName)
	{
		CustomQueryOptionToken customQueryOptionToken = null;
		for (int i = 0; i < queryOptions.Count; i++)
		{
			if (queryOptions[i].Name == queryOptionName)
			{
				if (customQueryOptionToken != null)
				{
					throw new ODataException(Strings.QueryOptionUtils_QueryParameterMustBeSpecifiedOnce(queryOptionName));
				}
				customQueryOptionToken = queryOptions[i];
				queryOptions.RemoveAt(i);
				i--;
			}
		}
		return customQueryOptionToken?.Value;
	}

	internal static List<CustomQueryOptionToken> ParseQueryOptions(Uri uri)
	{
		List<CustomQueryOptionToken> list = new List<CustomQueryOptionToken>();
		string text = uri.Query.Replace('+', ' ');
		int num;
		if (text != null)
		{
			if (text.Length > 0 && text[0] == '?')
			{
				text = text.Substring(1);
			}
			num = text.Length;
		}
		else
		{
			num = 0;
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = i;
			int num3 = -1;
			for (; i < num; i++)
			{
				switch (text[i])
				{
				case '=':
					if (num3 < 0)
					{
						num3 = i;
					}
					continue;
				default:
					continue;
				case '&':
					break;
				}
				break;
			}
			string text2 = null;
			string text3 = null;
			if (num3 >= 0)
			{
				text2 = text.Substring(num2, num3 - num2);
				text3 = text.Substring(num3 + 1, i - num3 - 1);
			}
			else
			{
				text3 = text.Substring(num2, i - num2);
			}
			text2 = ((text2 == null) ? null : Uri.UnescapeDataString(text2).Trim());
			text3 = ((text3 == null) ? null : Uri.UnescapeDataString(text3).Trim());
			list.Add(new CustomQueryOptionToken(text2, text3));
			if (i == num - 1 && text[i] == '&')
			{
				list.Add(new CustomQueryOptionToken(null, string.Empty));
			}
		}
		return list;
	}
}
