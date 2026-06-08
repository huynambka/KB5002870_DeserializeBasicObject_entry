using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.QuickActionMessageCard;

internal static class MessageCardUtil
{
	private static Dictionary<char, string> dicEscapes = new Dictionary<char, string>
	{
		{ '\\', "\\\\" },
		{ '*', "\\*" },
		{ '`', "\\`" },
		{ '_', "\\_" },
		{ '{', "\\{" },
		{ '}', "\\}" },
		{ '[', "\\[" },
		{ ']', "\\]" },
		{ '(', "\\(" },
		{ ')', "\\)" },
		{ '#', "\\#" },
		{ '+', "\\+" },
		{ '-', "\\-" },
		{ '.', "\\." },
		{ '!', "\\!" }
	};

	internal static string Encode(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < value.Length; i++)
		{
			if (dicEscapes.ContainsKey(value[i]))
			{
				stringBuilder.Append(dicEscapes[value[i]]);
			}
			else
			{
				stringBuilder.Append(value[i]);
			}
		}
		return stringBuilder.ToString();
	}
}
