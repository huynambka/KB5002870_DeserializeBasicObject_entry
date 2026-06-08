using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002190 RID: 8592
	internal class TokenReplacer
	{
		// Token: 0x060151D9 RID: 86489 RVA: 0x008229CC File Offset: 0x00820BCC
		internal TokenReplacer(Dictionary<string, string> tokenMap)
		{
			if (tokenMap == null)
			{
				throw new ArgumentNullException("tokenMap");
			}
			this.tokenMap = new Dictionary<string, string>(tokenMap);
			this.LogTokens();
		}

		// Token: 0x060151DA RID: 86490 RVA: 0x008229F4 File Offset: 0x00820BF4
		internal string ReplaceStart(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			ULS.SendTraceTag(787416U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: replacing the token at the start of the string '{0}'", new object[] { value });
			foreach (string text in this.tokenMap.Keys)
			{
				if (value.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(787417U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Token Replacement: replacing the token '{0}' in string '{1}' with '{2}'", new object[]
					{
						text,
						value,
						this.tokenMap[text]
					});
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.tokenMap[text]);
					stringBuilder.Append(value.Substring(text.Length));
					return stringBuilder.ToString();
				}
			}
			ULS.SendTraceTag(787418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: no matching token found in {0}", new object[] { value });
			return value;
		}

		// Token: 0x060151DB RID: 86491 RVA: 0x00822B20 File Offset: 0x00820D20
		private void LogTokens()
		{
			foreach (KeyValuePair<string, string> keyValuePair in this.tokenMap)
			{
				ULS.SendTraceTag(787419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Token Replacement: Token: '{0}', ReplacementValue: '{1}'", new object[] { keyValuePair.Key, keyValuePair.Value });
			}
		}

		// Token: 0x0400DBE3 RID: 56291
		private Dictionary<string, string> tokenMap;
	}
}
