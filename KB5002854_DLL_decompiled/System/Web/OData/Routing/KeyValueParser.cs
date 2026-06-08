using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;

namespace System.Web.OData.Routing;

internal static class KeyValueParser
{
	private static readonly Regex _stringLiteralRegex = new Regex("^'([^']|'')*'$", RegexOptions.Compiled);

	public static Dictionary<string, string> ParseKeys(string segment)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int i = 0;
		int num = 0;
		for (; i < segment.Length; i++)
		{
			if (segment[i] != '=')
			{
				continue;
			}
			string text = segment.Substring(num, i - num);
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new ODataException(Error.Format(SRResources.NoKeyNameFoundInSegment, num, segment));
			}
			if (text.Contains("'"))
			{
				if (dictionary.Count != 0)
				{
					throw new ODataException(Error.Format(SRResources.NoKeyNameFoundInSegment, num, segment));
				}
				CheckSingleQuote(segment, segment);
				dictionary.Add(string.Empty, segment);
				return dictionary;
			}
			i++;
			num = i;
			for (; i <= segment.Length; i++)
			{
				if (i == segment.Length || segment[i] == ',')
				{
					string value = segment.Substring(num, i - num);
					if (string.IsNullOrWhiteSpace(value))
					{
						throw new ODataException(Error.Format(SRResources.NoValueLiteralFoundInSegment, text, num, segment));
					}
					if (dictionary.ContainsKey(text))
					{
						throw new ODataException(Error.Format(SRResources.DuplicateKeyInSegment, text, segment));
					}
					CheckSingleQuote(value, segment);
					dictionary.Add(text, value);
					num = i + 1;
					break;
				}
				if (segment[i] != '\'')
				{
					continue;
				}
				for (i++; i <= segment.Length; i++)
				{
					if (i == segment.Length)
					{
						throw new ODataException(Error.Format(SRResources.UnterminatedStringLiteral, num, segment));
					}
					if (segment[i] == '\'')
					{
						if (i + 1 == segment.Length || segment[i + 1] != '\'')
						{
							break;
						}
						i++;
					}
				}
			}
		}
		if (dictionary.Count == 0 && !string.IsNullOrWhiteSpace(segment))
		{
			CheckSingleQuote(segment, segment);
			dictionary.Add(string.Empty, segment);
		}
		return dictionary;
	}

	private static void CheckSingleQuote(string value, string segment)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (value.StartsWith("'", StringComparison.Ordinal))
		{
			if (!_stringLiteralRegex.IsMatch(value))
			{
				throw new ODataException(Error.Format(SRResources.LiteralHasABadFormat, value, segment));
			}
			return;
		}
		int num = value.Count((char c) => c == '\'');
		if (num != 0 && num != 2)
		{
			throw new ODataException(Error.Format(SRResources.InvalidSingleQuoteCountForNonStringLiteral, value, segment));
		}
		if (num != 0 && !value.EndsWith("'", StringComparison.Ordinal))
		{
			throw new ODataException(Error.Format(SRResources.LiteralHasABadFormat, value, segment));
		}
	}
}
