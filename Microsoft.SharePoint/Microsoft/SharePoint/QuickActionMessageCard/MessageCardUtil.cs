using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.QuickActionMessageCard
{
	// Token: 0x020011E6 RID: 4582
	internal static class MessageCardUtil
	{
		// Token: 0x0600B6D7 RID: 46807 RVA: 0x00495980 File Offset: 0x00493B80
		internal static string Encode(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < value.Length; i++)
			{
				if (MessageCardUtil.dicEscapes.ContainsKey(value[i]))
				{
					stringBuilder.Append(MessageCardUtil.dicEscapes[value[i]]);
				}
				else
				{
					stringBuilder.Append(value[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04006B66 RID: 27494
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
	}
}
