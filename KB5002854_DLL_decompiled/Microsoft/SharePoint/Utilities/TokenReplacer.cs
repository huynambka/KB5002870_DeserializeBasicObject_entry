using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class TokenReplacer
{
	private Dictionary<string, string> tokenMap;

	internal TokenReplacer(Dictionary<string, string> tokenMap)
	{
		if (tokenMap == null)
		{
			throw new ArgumentNullException("tokenMap");
		}
		this.tokenMap = new Dictionary<string, string>(tokenMap);
		LogTokens();
	}

	internal string ReplaceStart(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		ULS.SendTraceTag(787416u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: replacing the token at the start of the string '{0}'", value);
		foreach (string key in tokenMap.Keys)
		{
			if (value.StartsWith(key, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(787417u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Token Replacement: replacing the token '{0}' in string '{1}' with '{2}'", key, value, tokenMap[key]);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(tokenMap[key]);
				stringBuilder.Append(value.Substring(key.Length));
				return stringBuilder.ToString();
			}
		}
		ULS.SendTraceTag(787418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: no matching token found in {0}", value);
		return value;
	}

	private void LogTokens()
	{
		foreach (KeyValuePair<string, string> item in tokenMap)
		{
			ULS.SendTraceTag(787419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: Token: '{0}', ReplacementValue: '{1}'", item.Key, item.Value);
		}
	}
}
